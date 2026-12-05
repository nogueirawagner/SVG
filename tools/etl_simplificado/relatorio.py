"""Gera o documento de conferência final sem alterar dados ou fazer novas consultas."""
import json, html
from collections import Counter
from pathlib import Path

root=Path('artifacts/etl-simplificado-20261203')
if (root/'etapa2-revisada.json').exists():
    # Não sobrescreve os status atuais com o relatório anterior, que marcava tudo pendente.
    import runpy
    runpy.run_path(str(Path(__file__).with_name('revalidar.py')), run_name='__main__')
    raise SystemExit(0)
d=json.loads((root/'etapa2.json').read_text(encoding='utf-8'))
contagem=Counter(x['consultaMaps']['status'] for x in d['documentos'])
cache=json.loads((root/'api-cache.json').read_text(encoding='utf-8'))
lines=['PLANEJAMENTOS SIMPLIFICADOS — CONFERÊNCIA ETL','Inventário conferido em 03/12/2026',
       'Escopo: informações preliminares, alvos e endereço. Nenhuma imagem, operador ou viatura será importado.',
       '119 documentos de origem; 94 conteúdos distintos: 82 registros de planejamento e 12 complementos.',
       'Versões Word/PDF continuam separadas para conferência: 82 registros NÃO significa 82 operações distintas.',
       'Seção: SOR. Criador: matrícula 17213215; resolver o ID na base de destino.',
       'Usar somente a data do conteúdo. Horário ausente não foi substituído por meia-noite.',
       'Nenhum registro aprovado para carga. Nenhuma migration criada ou executada.',
       '', 'RESULTADO DA ETAPA 2',f'{len(cache)} links únicos processados pelo GoogleMapsService, com cache por link.',
       json.dumps(dict(contagem),ensure_ascii=False),
       'Diagnóstico confirmado em consulta real: Places Text Search rejeita coordenadas com INVALID_ARGUMENT e orienta usar Reverse Geocoding.',
       'Links /maps/search/<coordenadas> também não são interpretados pelo serviço atual.',
       'Geocodificação reversa NÃO autorizada. Casos não resolvidos serão analisados manualmente.',
       'Auditoria da origem: 74 registros com link no resumo; 73 rotulados exclusivamente como alvo e 1 como Alvo / Drop Off (D048), separado para análise manual.',
       'Nenhum dos links selecionados foi retirado de ZPH ou apoio aéreo. Links do alvo podem redirecionar para um ponto identificado por coordenadas; isso não significa ausência de link no documento.',
       'Nome/endereço/coordenadas retornados pela API são CANDIDATOS: conferir contra o documento antes da carga.',
       'OCR antigo é evidência textual não conferida. Não completar nomes, filiação ou documentos por suposição.']
labels={'OrdemServico':'Nº OS','UnidadeApoio':'Unidade de apoio','MBA':'MBA','MP':'MP','NumeroMBA':'Nº MBA','Endereco':'Endereço no documento','Link_Endereco_Alvo':'Link do endereço do alvo (resumo)'}
def val(v):return 'NÃO INFORMADO / PENDENTE' if v is None else 'Sim' if v is True else 'Não' if v is False else str(v)
for x in d['documentos']:
    lines+=['','='*90,x['referencia']+' — '+x['nomeArquivo'],'Pasta: '+x['pasta'],
            'Situação: '+('EXCLUÍDO — MÚLTIPLOS ENDEREÇOS' if x['excluidoMultiplosEnderecos'] else 'PENDENTE DE CONFERÊNCIA'),
            'Data do conteúdo: '+val(x['dataConteudo']),'Hora do apoio: '+val(x['horaApoio'])]
    for k,label in labels.items():lines.append(label+': '+val(x['campos'][k].get('valor')))
    lines+=['ALVOS:']
    if not x['alvos']:lines+=['Identificação não estruturada; consultar transcrição e fonte.']
    for i,a in enumerate(x['alvos'],1):
        lines.append('Alvo '+str(i)+' — '+a['status'])
        for k in ['Nome','Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento']:lines.append('  '+k+': '+val(a[k]))
        lines+=['  PENDÊNCIA: '+p for p in a['pendencias']]
    lines+=['RESULTADO API (não aprovado):','Status: '+x['consultaMaps']['status'],
            'Referência: '+val(x['Referencia']),'Latitude: '+val(x['Latitude']),'Longitude: '+val(x['Longitude'])]
    if x['consultaMaps'].get('motivo'):lines.append('Motivo: '+x['consultaMaps']['motivo'])
    lines+=['PENDÊNCIAS:',*['- '+p for p in x['pendencias']],
            'PRELIMINARES — TEXTO DE EVIDÊNCIA:',*x.get('textoPreliminares',[]),
            'IDENTIFICAÇÃO — TEXTO DE EVIDÊNCIA:',*x['textoIdentificacao'],
            'IDENTIFICAÇÃO — OCR NÃO CONFERIDO:',*x['textoOCRNaoConferido'],
            'LINKS CANDIDATOS / DIVERGENTES:',*x['linksAlternativosEndereco'],
            'FONTES:',*[f['nome']+' | '+f['url'] for f in x['fontes']]]
lines+=['','COMPLEMENTOS — NÃO CRIAR PLANEJAMENTOS SEPARADOS']
for x in d['complementos']:lines+=[x['referencia']+' — '+x['nome'],*[f['url'] for f in x['fontes']]]
text='\n'.join(lines)+'\n'
(root/'Planejamentos-Simplificados-Conferencia.txt').write_text(text,encoding='utf-8-sig')
(root/'Planejamentos-Simplificados-Conferencia.html').write_text('<!doctype html><html lang="pt-BR"><meta charset="utf-8"><title>Planejamentos — ETL textual</title><style>body{max-width:1050px;margin:40px auto;padding:20px;font:16px/1.5 system-ui;color:#17283c}pre{white-space:pre-wrap;overflow-wrap:anywhere;font:inherit}h1{color:#123b61}@media print{body{margin:0}}</style><h1>Planejamentos simplificados — conferência ETL</h1><pre>'+html.escape(text)+'</pre></html>',encoding='utf-8')
print(json.dumps({'registros':dict(contagem),'links':dict(Counter(x['status'] for x in cache.values()))},ensure_ascii=False))
