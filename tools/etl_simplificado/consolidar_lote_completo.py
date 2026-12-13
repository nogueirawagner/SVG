"""Reúne todos os registros da planilha, preservando seção histórica e correções.

Não gera migrations, não acessa o banco e não sobrescreve a fonte conferida.
"""
import copy
import hashlib
import json
from collections import Counter
from datetime import datetime
from pathlib import Path

import openpyxl
from correcoes_20261213 import EXCLUIDOS

ROOT = Path(__file__).resolve().parents[2]
WORKBOOK = Path(r'C:\Users\engno\Desktop\ETL SOE II.xlsx')
PREVIOUS = ROOT / 'artifacts/etl-selecao-sor-20261206'
NEW = ROOT / 'artifacts/etl-soe-ii-20261211'
OUT = ROOT / 'artifacts/etl-lote-completo-20261212'


def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()


def read(path):
    return json.loads(path.read_text(encoding='utf-8-sig'))


def serialize(value):
    return value.isoformat() if isinstance(value, datetime) else value


def main():
    source_txt = PREVIOUS / 'Consolidacao_Planejamentos_SOR.txt'
    checked_path = PREVIOUS / 'carga/dados-conferidos.json'
    checked = read(checked_path)
    # Never silently replace more recent manual edits with an older JSON snapshot.
    assert checked['sha256Fonte'] == digest(source_txt), 'TXT conferido mudou: atualizar leitura antes de consolidar.'
    original_hash = digest(WORKBOOK)
    workbook = openpyxl.load_workbook(WORKBOOK, data_only=True)
    tabs = {}
    for sheet in workbook:
        headers = [cell.value for cell in sheet[1]]
        tabs[sheet.title] = [dict(zip(headers, map(serialize, row))) for row in sheet.iter_rows(min_row=2, values_only=True)]
    rows = [r for r in tabs['Planejamento'] if r.get('LinkArquivoOrigem')]
    control = {r['LinkArquivoOrigem']:r for r in tabs['ControleETL']}
    complement = {r['LinkArquivoOrigem']:r for r in tabs['Complementacao']}
    sor = {r['origem']:r for r in checked['registros']}
    sor_evidence = {r['link']:r for r in read(PREVIOUS / 'consolidacao.json')['registros']}
    soe = {r['linkArquivoOrigem']:r for r in read(NEW / 'Consolidacao_Planejamentos_SOE_II.json')['registros']}
    assert len(rows) == 123
    assert len({r['LinkArquivoOrigem'] for r in rows}) == 123
    records = []
    for row_number, row in enumerate(rows, 2):
        link = row['LinkArquivoOrigem']
        if complement[link]['ETL_ID'] in EXCLUIDOS:continue
        if link in sor:
            old = sor[link]
            evidence = sor_evidence[link]
            proposal = copy.deepcopy(old['planejamento'])
            for key in ('MBA', 'MP'):
                proposal[key] = {'Sim':True, 'Não':False, None:None}[proposal.get(key)]
            targets = copy.deepcopy(old['alvos'])
            for target in targets:
                if not target.get('Nome'): target['Nome'] = 'DESCONHECIDO'
            r = dict(nomeArquivo=evidence['arquivo'], fileId=evidence['fileId'],
                     linkArquivoOrigem=link, proposta=proposal, alvos=targets,
                     referenciaAnterior=old['referencia'],
                     origemExtracao=str(source_txt), sha256FonteConferida=checked['sha256Fonte'],
                     status='CONFERIDO NO LOTE ANTERIOR — COORDENADAS PREENCHIDAS',
                     pendencias=[], observacoes=['Correções manuais e coordenadas do TXT conferido preservadas.'],
                     evidencias=evidence['evidencias'], foraCargaMultiendereco=False)
        else:
            assert link in soe, 'Arquivo sem extração: '+link
            r = copy.deepcopy(soe[link])
            r['origemExtracao'] = str(NEW / 'documentos-extraidos.json')
        r['referencia'] = complement[link]['ETL_ID']
        r['linhaPlanilha'] = row_number
        r['planilha'] = row
        r['controlePlanilha'] = control[link]
        r['complementacaoPlanilha'] = complement[link]
        # User explicitly requires the historical section, not current operator membership.
        r['proposta']['Secao'] = row['Secao']
        r['proposta']['Matricula'] = str(row['Matricula'])
        r['origemSecao'] = 'Coluna Secao da planilha; seção histórica do planejamento.'
        records.append(r)
    summary = dict(totalPlanejamentos=len(records),
                   porSecao=dict(Counter(r['proposta']['Secao'] for r in records)),
                   alvosTranscritos=sum(len(r['alvos']) for r in records),
                   status=dict(Counter(r['status'] for r in records)),
                   comCoordenadas=sum(r['proposta'].get('Latitude') is not None and r['proposta'].get('Longitude') is not None for r in records))
    payload = dict(planilha=str(WORKBOOK), sha256Planilha=original_hash,
                   regraSecao='Preservar a seção histórica da coluna Secao, independentemente da seção atual do responsável.',
                   resumo=summary, registros=records)
    OUT.mkdir(parents=True, exist_ok=True)
    (OUT / 'Consolidacao_Planejamentos.json').write_text(json.dumps(payload, ensure_ascii=False, indent=2), encoding='utf8')
    report = ['CONSOLIDAÇÃO COMPLETA — SOR E SOE II', 'Atualização: 13/12/2026', '',
              'Fonte: '+str(WORKBOOK), 'SHA-256: '+original_hash,
              'Escopo: 122 registros ativos — 36 SOR e 86 SOE II; uma exclusão solicitada em 13/12/2026. Planilha original preservada.',
              'A seção histórica é preservada conforme a planilha. A mudança de seção do responsável não altera os registros pretéritos.',
              'Matrícula e seção são campos independentes; a matrícula segue a coluna Matricula de cada linha.',
              'Os 36 SOR incorporam a conferência anterior, incluindo as coordenadas preenchidas manualmente.',
              'Os 86 SOE II ativos foram processados para geolocalização. Os pontos inequívocos dos links ALVO foram extraídos; consultas adicionais à API foram registradas.',
              'Pontos de câmera/Street View, ZPH, desembarque e rotas não foram usados como endereço do alvo. Casos ambíguos continuam pendentes.',
              'Coordenadas preenchidas não representam aprovação das demais informações do planejamento.',
              'Sem extração de fotos, operadores ou viaturas. Nenhuma migration gerada ou executada.',
              'Este documento substitui o recorte parcial anterior que continha apenas SOE II.',
              'O texto dos documentos SOE II foi obtido pelo Drive; não houve conferência visual integral dos originais.',
              '', 'RESUMO', json.dumps(summary, ensure_ascii=False, indent=2), '', 'ÍNDICE DE CONFERÊNCIA']
    for r in records:
        report.append(f"{r['referencia']} | {r['proposta']['Secao']} | {r['nomeArquivo']} | {r['status']}")
        report.extend('  - '+p for p in r['pendencias'])
        note=r['controlePlanilha'].get('Observacoes')
        if note: report.append('  - Observação da planilha: '+note)
    for r in records:
        report += ['', '='*90, r['referencia']+' — '+r['nomeArquivo'],
                   'Seção histórica: '+r['proposta']['Secao'], 'Status: '+r['status'],
                   'Origem: '+r['linkArquivoOrigem'], 'Linha da planilha: '+str(r['linhaPlanilha']),
                   '', 'DADOS PROPOSTOS PARA CONFERÊNCIA']
        report.extend('  '+k+': '+('' if v is None else str(v)) for k,v in r['proposta'].items())
        for i,a in enumerate(r['alvos'],1):
            report += ['', 'ALVO '+str(i)]
            report.extend('  '+k+': '+('' if v is None else str(v)) for k,v in a.items() if k not in ('Evidencia','indice'))
        report += ['', 'PENDÊNCIAS'] + (r['pendencias'] or ['Nenhuma pendência textual registrada.'])
        report += ['', 'OBSERVAÇÕES'] + r.get('observacoes',[])
        if r['controlePlanilha'].get('Observacoes'): report.append('Planilha: '+r['controlePlanilha']['Observacoes'])
        report += ['', 'VALORES DA PLANILHA', json.dumps(r['planilha'],ensure_ascii=False,indent=2),
                   '', 'EVIDÊNCIAS DA EXTRAÇÃO', json.dumps(r['evidencias'],ensure_ascii=False,indent=2)]
        if r.get('linksEndereco'): report += ['Candidatos do endereço (não selecionados automaticamente):']+r['linksEndereco']
        if r.get('geolocalizacao'): report += ['', 'GEOLOCALIZAÇÃO E RASTREABILIDADE',json.dumps(r['geolocalizacao'],ensure_ascii=False,indent=2)]
        if r.get('confirmacaoUsuario'): report += ['', 'CONFIRMAÇÃO DO USUÁRIO',json.dumps(r['confirmacaoUsuario'],ensure_ascii=False,indent=2)]
    (OUT / 'Consolidacao_Planejamentos.txt').write_text('\n'.join(report)+'\n',encoding='utf8')
    assert digest(WORKBOOK)==original_hash
    assert len({r['referencia'] for r in records})==122
    assert not any(r['referencia'] in EXCLUIDOS for r in records)
    assert summary['porSecao']=={'SOR':36,'SOE II':86}
    assert all(r['proposta']['Secao']==r['planilha']['Secao'] for r in records)
    print(json.dumps(summary,ensure_ascii=False,indent=2))


if __name__=='__main__':
    main()
