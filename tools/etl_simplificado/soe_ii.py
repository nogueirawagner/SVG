"""Etapa textual SOE II: somente arquivos selecionados, sem API ou banco.

Os nomes abaixo são transcrições do texto retornado pelo Drive, não identificação
por retratos. Evidências completas acompanham cada proposta para conferência.
"""
import argparse
import hashlib
import json
import re
import unicodedata
from collections import Counter, defaultdict
from datetime import datetime
from pathlib import Path

import openpyxl

NOMES = '''ESMAEL PEREIRA DA SILVA
JOSÉ FRANCISCO COELHO CORREIA
JUSSARA JOULLIE DE AGUIAR
JEFERSON FIRMINO DE MORAIS
ÍTALO LAGO LEMOS LOPES
GEORGE EDUARDO DA SILVA DE SOUSA
FÁBIO DA SILVA SOUSA
MILTON DE ASSIS MACHADO
SAMUEL VALADARES VIANA MOREIRA
THIAGO VIEIRA GOMES
HELBERT DA COSTA ALVES|VINICIUS FERREIRA DIAS
ERIBERTO AMARO DOS SANTOS JÚNIOR
PEDRO HENRIQUE DE OLIVEIRA SOUZA|MAGNUM BRITO DE OLIVEIRA ADORNELAS
GUILHERME VINÍCIUS DA SILVA SALIM
LEONARDO CÔPO LIMA
PEDRO HENRIQUE BARBOSA FELIX
KÁTIA LORENA DE ALBUQUERQUE|THIAGO RODRIGUES BEZERRA
WELLINGTON SIQUEIRA DAS CHAGAS
KATHYUCIA COSTA SANTOS
NEY LUCAS NUNES DE SOUSA SILVA
Rafael Carvalho da Silva
Priscila Vieira da Mota
JEREMIAS BARBOSA DA SILVA
EDILSON CORDEIRO RODRIGUES
RAQUEL PEREIRA DA SILVA|JOHNE DE SOUSA LIMA
PEDRO JONAS MELO ALBUQUERQUE NASCIMENTO
GERSON BRENDO MOREIRA FERREIRA
GUILHERME MARTINS DA SILVA
Paulo Joel Lopes de Merello
José Fernando Teófilo da Silva Júnior
RAFAEL DOS SANTOS BARBOSA|FELIPE DOS SANTOS BARBOSA
MARCOS VINÍCIUS DE OLIVEIRA CARDOSO
DEIVID RIBEIRO DE MELO
ALDO HENRIQUE GOMES COSTA
VANESSA PARAGUASSU DOS SANTOS|MAICON ALVES PARAGUASSU DA SILVA
PAULO CEZAR DE MORAIS JÚNIOR
FRANCISCO ROBSON PEREIRA DA SILVA DUTRA
DANIEL MOREIRA DA SILVA
ANTÔNIO CARLOS RODRIGUES DOS SANTOS
BRUNO HENRIQUE ALVES DA SILVA|MARCIO LUCAS ALVES BIZERRA DO NASCIMENTO
WALISSON BATISTA DE ALMEIDA|CINARA BARBOSA VIEIRA DE FARIA
CLEITON RIBEIRO GAMA
DANIEL GOMES TEIXEIRA DA CRUZ
THYAGO HENRIQUE SOARES CAVALCANTE
GIAN LUCAS BARBOSA FERREIRA
DAVYSSON VICTOR ARAÚJO BARBOSA
PABLO ERICK FERREIRA DE LIMA
JOÃO CARLOS DE OLIVEIRA ALVES
MANOEL FRANCISCO PESSOA|ANTONIO CARLOS PESSOA
MICHAEL DOUGLAS LOPES DE SOUSA
JEILSON BATISTA CAPUCHINHO
ALEX AMANÇO DE SOUZA
ANDRE CARLOS FERREIRA DA SILVA
MARIA CLARA GONÇALVES DE OLIVEIRA
WANDERSON KAÍQUE RIBEIRO DA SILVA


LUIZ AUGUSTO BEZERRA DE SOUZA
PAULO GABRIEL MEDEIROS MOREIRA
DANIEL DE ANDRADE DOS SANTOS
FRANCICARLA PEREIRA DA SILVA
ALEXANDRE DE JESUS
SEBASTIÃO GRIGÓRIO DOS SANTOS JUNIOR|JOICE LOPES MAGALHÃES
GUSTAVO JUNIOR PEREIRA|GUILHERME ROBERT PEREIRA
LUAN ALVES RIBEIRO
RAFAEL LYNCON DO NASCIMENTO OLIVEIRA
DIEGO CAMPOS NEGRÃO
ELIAS JOSÉ GONÇALVES|YAGO RICHARD SANTOS PEREIRA
ALEXANDRE TELES SILVA|REINALDO ANTONIO MEIRELES GONCALVES|VICTOR HUGO MOREIRA DA SILVA SOUSA|DIEGO MOISES DE OLIVEIRA TELES|FELYPE KHERMAN FERREIRA|WILLIAM TELES SILVA|KENNEDY RIBEIRO DE ASSUNÇAO|ANDRE LUIZ NUNES COUTO|CHARLES GUARÁ TELES|LUAN MOREIRA ESTEVES DE MATOS
GUILHERME FERREIRA DA GUIRRA
DAVID BARROS OLIVEIRA
SHAIANE FROTA PRACIANO|CÉSAR VITOR AMINADADE SOUZA
ELIAS LOPES DAMASCENO|JACIARA LIMA DOS REIS DAMASCENO
ELIZANDRO BERNARDES DUTRA
RYAN MARQUES FERREIRA
JOÃO FELIPE CUNHA PEREIRA
PAULO HENRIQUE DE SOUZA RODRIGUES
ELOI FEITOZA DE SOUZA
JOSÉ RENAN FERREIRA DE FARIAS
HEIGO HENRIQUE REIS CARVALHO
IAGO AMORIM ALMEIDA
THIAGO PEREIRA DE OLIVEIRA
MATEUS GERMANO AZEVEDO OLIVEIRA
DIEGO CAMPOS NEGRÃO
EDER GERALDO MACHADO|RODRIGO GOMES LISBOA
JULIANO OLIVEIRA BUENO
ELISETE SILVIA DE SOUZA'''.splitlines()
assert len(NOMES) == 87

def norm(s):
    return ''.join(c for c in unicodedata.normalize('NFD', s) if unicodedata.category(c) != 'Mn').upper()

def clean(s):
    s = s.replace('\r', '')
    s = re.sub(r'POLÍCIA CIVIL DO DISTRITO FEDERAL\s*DIVISÃO DE OPERAÇÕES ESPECIAIS\s*SEÇÃO DE OPERAÇÕES ESPECIAIS II', '\n', s, flags=re.I)
    return '\n'.join(re.sub(r'[ \t]+', ' ', l).strip() for l in s.splitlines() if l.strip())

HEAD = re.compile(r'INTRODUÇÃO|INFORMAÇÕES PRELIMINARES|IDENTIFICAÇÃO (?:DOS? )?ALVOS?|(?<=\. )ALVOS?(?=\s*:)|ENDEREÇOS? DOS? ALVOS?|LOCALIZAÇÃO DOS ALVOS|LOCALIZAÇÃO DA EQUIPE|IMAGENS\s*:|QUADRO\s*(?:DE\s*)?(?:FUNÇÕES|HORÁRIOS)|COMUNICAÇÕES DURANTE TRAJETO|PECULIARIDADES|RESUMO DAS? ROTAS|RESUMO DAS LOCALIZAÇÕES', re.I)

def sections(text):
    t = clean(text)
    matches = list(HEAD.finditer(t))
    result = {}
    for i, m in enumerate(matches):
        end = matches[i+1].start() if i+1 < len(matches) else len(t)
        body = t[m.end():end].strip(' :\n')
        # Remove a standalone following section number, never digits from a DOB.
        body = re.sub(r'(?:\n|(?<=\s))\d{1,2}\.\s*$', '', body).strip()
        h = norm(m[0])
        key = ('preliminares' if 'PRELIMINARES' in h or h=='INTRODUCAO' else 'alvos' if 'IDENTIFICACAO' in h or h in ('ALVO','ALVOS') else 'endereco' if h.startswith('ENDEREC') else 'multiplos' if h=='LOCALIZACAO DOS ALVOS' else 'localizacoes' if 'RESUMO DAS LOCALIZACOES' in h else 'horarios' if 'HORARIOS' in h else h)
        result[key] = (result.get(key, '')+'\n'+body).strip()
    return result

def first(pattern, text, group=1):
    m = re.search(pattern, text, re.I)
    return m[group].strip(' ;,.') if m else None

def urls(text):
    return list(dict.fromkeys(u.rstrip('.,;)') for u in re.findall(r'https?://[^\s<>]+', text)))

def iso_date(s):
    try:
        return datetime.strptime(s, '%d/%m/%Y' if len(s)==10 else '%d/%m/%y').date().isoformat()
    except (TypeError, ValueError):
        return None

def cpf_ok(s):
    n = re.sub(r'\D', '', s)
    if len(n)!=11 or len(set(n))==1: return False
    for end in (9,10):
        v = sum(int(n[i])*(end+1-i) for i in range(end))*10%11
        if (0 if v==10 else v)!=int(n[end]): return False
    return True

def target_fields(name, text):
    # A segment always belongs to one named person, not the complete page.
    a = dict(Nome=name, Alcunha=None, NomeMae=None, NomePai=None, CPF=None, RG=None, DataNascimento=None, FiliacaoTexto=None)
    a['Alcunha'] = first(r'(?:vulgo|alcunha)\s*:?\s*[“"\(]?([^\n”"\),]+)', text)
    a['CPF'] = first(r'\bCPF\s*[.:º°n\s-]*([\d][\d. -]{8,18}\d)', text)
    a['RG'] = first(r'\bRG\s*[.:º°n\s-]*(\d[\d. -]*(?:\s*/?\s*(?:SSP\s*/?\s*[A-Z]{2}|IFP\s*/?\s*[A-Z]{2}|DF))?)', text)
    for k, label in [('NomeMae',r'(?:Nome da m[ãa]e|M[ãa]e)'),('NomePai',r'(?:Nome do pai|Pai)'),('FiliacaoTexto',r'Filia[çc][ãa]o')]:
        a[k] = first(label+r'\s*:\s*([^\n]+)', text)
        if k=='NomeMae' and a[k]:a[k]=re.split(r'\s*/?\s*Pai\s*:',a[k],flags=re.I)[0].strip(' /')
    date = first(r'(?:\bD[.\s]*N|Data de nascimento|NASC(?:IMENTO)?)[.\s]*:\s*(\d{2}/\d{2}/\d{2,4})', text)
    a['DataNascimento'] = iso_date(date)
    a['Evidencia'] = text.strip()
    return a

def run(workbook, out):
    before = hashlib.sha256(workbook.read_bytes()).hexdigest()
    w = openpyxl.load_workbook(workbook, data_only=True)
    tabs = {s.title:[dict(zip([c.value for c in s[1]], r)) for r in s.iter_rows(min_row=2,values_only=True)] for s in w}
    control = {r['LinkArquivoOrigem']:r for r in tabs['ControleETL']}
    complement = {r['LinkArquivoOrigem']:r for r in tabs['Complementacao']}
    docs = json.loads((out/'documentos-extraidos.json').read_text(encoding='utf8'))
    selected = [r for r in tabs['Planejamento'] if r.get('Secao')=='SOE II']
    assert len(selected)==len(docs)==87
    assert {r['LinkArquivoOrigem'] for r in selected} == {d['planilha']['LinkArquivoOrigem'] for d in docs}
    records = []
    for index, d in enumerate(docs, 1):
        p = d['planilha']; link=p['LinkArquivoOrigem']; c=control[link]; comp=complement[link]
        ref=comp['ETL_ID']; notes=[]; warnings=[]
        s=sections(d['texto']); pre=s.get('preliminares',''); identification=s.get('alvos',s.get('multiplos','')); addr=s.get('endereco','')
        if not identification and NOMES[index-1]: warnings.append('Seção de identificação não segmentada: conferir texto integral.')
        # Match only names explicitly transcribed; do not infer family roles.
        flat = re.sub(r'\s+', ' ', identification)
        names=NOMES[index-1].split('|') if NOMES[index-1] else []
        positions=[]
        for name in names:
            pos=norm(flat).find(norm(name))
            if pos<0: warnings.append('Nome transcrito não localizado automaticamente: '+name)
            positions.append(pos)
        alvos=[]
        for j, name in enumerate(names):
            start=positions[j]; end=positions[j+1] if j+1<len(names) and positions[j+1]>start else len(flat)
            segment=flat[start:end] if start>=0 else ''
            # Recover original line breaks by matching the segment in whitespace-normalized lines.
            lines=identification.splitlines(); offsets=[]; k=0
            for line in lines:
                offsets.append((k,line)); k+=len(line)+1
            segment='\n'.join(line[max(0,start-o):min(len(line),end-o)] for o,line in offsets if o+len(line)>start and o<end) if start>=0 else ''
            a=target_fields(name,segment)
            if a['CPF'] and not cpf_ok(a['CPF']): warnings.append('CPF com dígitos verificadores inválidos: '+name+'. Preservado sem correção.')
            if a['FiliacaoTexto']: notes.append('Filiação de '+name+' preservada sem inferir pai/mãe.')
            alvos.append(a)
        if not alvos: warnings.append('Pessoa-alvo não identificada no texto: confirmar quantidade e cadastro DESCONHECIDO.')
        if index==34 and alvos:
            alvos[0]['FiliacaoTexto']=alvos[0]['NomeMae']; alvos[0]['NomeMae']=None
            warnings.append('Rótulo Mãe contém dois nomes; papéis parentais não separados automaticamente.')
        if index==18: warnings.append('Nome ADELICE PEREIRA DE SIQUEIRA CHAGAS sem rótulo: confirmar vínculo, não tratado como segundo alvo.')
        if index==35:
            alvos[0]['NomeAlternativo']='VANESSA RODRIGUES DOS SANTOS'
            warnings.append('Confirmar se MAICON, descrito como cônjuge na identificação, também integra os alvos.')
        if index==4: warnings.append('Há referência a comparsa sem nome; confirmar quantidade de alvos.')
        if index==37: notes.append('JECCIANE excluída: documento diz expressamente Não é alvo.')
        date_text=first(r'\b(\d{2}/\d{2}/\d{2,4})',pre)
        date=iso_date(date_text)
        date_source='informações preliminares'
        if not date:
            date=p['DataPrevista'][:10]; date_source='planilha: data ausente nas informações preliminares'
            if 'confirmad' not in (c.get('Observacoes') or '').lower(): warnings.append('Data ausente nas informações preliminares; proposta usa a planilha.')
        elif date!=p['DataPrevista'][:10]:
            warnings.append('Data divergente: conteúdo '+date+'; planilha '+p['DataPrevista'][:10]+'. Proposta segue o conteúdo; conferir observação da planilha.')
        hm=re.search(r'\b([01]?\d|2[0-3])\s*(?::\s*([0-5]\d)|h\s*:?\s*([0-5]\d)?)(?!\d)',pre,re.I)
        hour_source='informações preliminares'
        if not hm:
            hm=re.search(r'\b([01]?\d|2[0-3])\s*(?::\s*([0-5]\d)|h\s*:?\s*([0-5]\d)?)(?!\d)',s.get('horarios',''),re.I)
            hour_source='primeiro horário do quadro' if hm else 'padrão solicitado: 05:00'
        hour=f'{int(hm[1]):02}:{hm[2] or hm[3] or "00"}' if hm else '05:00'
        os=first(r'Ordem de Servi[çc]o\s*(?:n[º°o.]?\s*)?(\d+\s*/\s*\d{4})',pre) or '000'
        unit=first(r'apoio\s+[àa]\s+([^,\n]+)',pre)
        if unit:
            unit=re.split(r'\s+(?:[-–]|em)\s+',unit,flags=re.I)[0]
            unit=re.sub(r'^(\d+)[ªº°a]?\s*DP\b',lambda m:'P'+str(int(m[1])),unit,flags=re.I).strip()
            unit=re.sub(r'^P0+(\d+)$',r'P\1',unit)
        if unit and unit!=p.get('UnidadeApoio'): warnings.append('Unidade divergente: conteúdo '+unit+'; planilha '+str(p.get('UnidadeApoio'))+'.')
        if re.sub(r'\s','',os)!=str(p.get('OrdemServico')): warnings.append('OS divergente/ausente: conteúdo '+os+'; planilha '+str(p.get('OrdemServico'))+'.')
        loc=s.get('localizacoes','')
        # PDFs may join two bullets or place the URL on the following bullet.
        loc=re.sub(r'(?<!\n)([•]|-\s+ALVO\b)', r'\n\1', loc, flags=re.I)
        loc_lines=[re.sub(r'^[•*\-\s]+','',l) for l in loc.splitlines() if l.strip()]; chosen=[]; evidence=[]
        for j,l in enumerate(loc_lines):
            if re.match(r'^(?:CASA\s+)?ALVO\b',l,re.I):
                e=l
                if not urls(e) and j+1<len(loc_lines) and loc_lines[j+1].startswith('http'):e+='\n'+loc_lines[j+1]
                evidence.append(e); chosen.extend(urls(e))
        chosen=list(dict.fromkeys(chosen))
        if index==9:
            # The second entry explicitly belongs to the other team (Alvo SOR).
            chosen=['https://maps.app.goo.gl/6L4Y4y2ESdsBkwY19']
            notes.append('Link Alvo SOR excluído: pertence à outra equipe; selecionado o item ALVO.')
        address_urls=urls(addr)
        if not chosen: warnings.append('Link ALVO não localizado no Resumo das Localizações; candidatos do endereço preservados para conferência.')
        if len(chosen)>1: warnings.append('Mais de um link ALVO no resumo; seleção manual necessária.')
        if len(chosen)==1 and address_urls and chosen[0] not in address_urls: warnings.append('Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.')
        addr_text=re.sub(r'https?://[^\s]+','',addr).strip()
        addr_text=re.sub(r'\s*\d{1,2}\.\s*$','',addr_text).strip()
        addr_text=re.sub(r'^[•*\s-]+','',addr_text)
        if not addr_text and index!=69: warnings.append('Endereço textual não localizado.')
        multi=index in {1,11,16,26,69}
        if multi: warnings.append('Múltiplos endereços/unidades residenciais: manter fora da carga automática.')
        proposal=dict(OrdemServico=os,UnidadeApoio=unit or p.get('UnidadeApoio'),DataPrevista=date+'T'+hour+':00',OrigemData=date_source,OrigemHorario=hour_source,Secao=p['Secao'],Matricula=p['Matricula'],MBA=bool(re.search(r'\bMBA\b',pre)),MP=bool(re.search(r'\bMP\b',pre)),NumeroMBA=first(r'\bMBA\s*(?:n[º°.]?\s*|:\s*)([\d./-]+)',pre),NumeroMP=first(r'\bMP\s*(?:n[º°.]?\s*|:\s*)([\d./-]+)',pre),Endereco=addr_text or None,Link_Endereco_Alvo=chosen[0] if len(chosen)==1 and not multi else None,Latitude=None,Longitude=None)
        records.append(dict(referencia=ref,nomeArquivo=d['nome'],fileId=d['id'],linkArquivoOrigem=link,planilha=p,controlePlanilha=c,complementacaoPlanilha=comp,proposta=proposal,alvos=alvos,foraCargaMultiendereco=multi,pendencias=list(dict.fromkeys(warnings)),observacoes=list(dict.fromkeys(notes)),linksAlvoResumo=chosen,linksEndereco=address_urls,evidencias={k:s.get(k,'') for k in ['preliminares','alvos','endereco','multiplos','horarios']}|{'localizacoesAlvo':'\n'.join(evidence)},status='FORA DA CARGA — MÚLTIPLOS ENDEREÇOS' if multi else 'PENDENTE DE CONFERÊNCIA' if warnings else 'EXTRAÍDO — AGUARDA GEOLOCALIZAÇÃO'))
    # Flag reused identity numbers across different names; never merge by name alone.
    rgs=defaultdict(list)
    for r in records:
        for a in r['alvos']:
            if a['RG']: rgs[re.sub(r'\D','',a['RG'])].append((r,a))
    for rg, entries in rgs.items():
        if len({norm(a['Nome']) for _,a in entries})>1:
            refs=', '.join(r['referencia'] for r,a in entries)
            for r,a in entries:
                r['pendencias'].append('RG repetido com nomes diferentes em '+refs+'. Conferir o original.')
                if not r['foraCargaMultiendereco']:r['status']='PENDENTE DE CONFERÊNCIA'
    from correcoes_20261213 import aplicar, EXCLUIDOS
    aplicar(records)
    points_path=out/'coordenadas-pontos.json'
    api_path=out/'coordenadas-api.json'
    points={r['referencia']:r for r in json.loads(points_path.read_text(encoding='utf8'))} if points_path.exists() else {}
    api={r['referencia']:r for r in json.loads(api_path.read_text(encoding='utf8'))} if api_path.exists() else {}
    reasons={
        1:'Dois locais: residência e mercado. Fora da carga automática.',
        4:'Resumo contém DROP OFF e PINO, sem item ALVO. Link da seção Endereço preservado para validação manual.',
        11:'Casas distintas para dois alvos. Fora da carga automática.',
        15:'Resumo rotula o mesmo link DROP OFF/ALVO; não é seguro assumir que marca o imóvel.',
        16:'Mais de uma banca (A-238/A-240 e A-269); resumo só informa DROP OFF. Fora da carga automática.',
        23:'Resumo não contém ALVO. Há um link na seção Endereço, preservado para validação manual.',
        24:'Resumo não contém ALVO. Há um link na seção Endereço, preservado para validação manual.',
        25:'Resumo só informa DROP OFF e hospitais; endereço sem link ALVO.',
        26:'Casa 09 e acesso interno à casa 10, onde o alvo também fica. Fora da carga automática até confirmação do recorte.',
        38:'API retornou localização do condomínio por busca textual, não o ponto exato identificado no link. Candidato preservado; requer confirmação.',
        42:'Link ALVO abre Street View. Coordenadas da câmera não foram utilizadas; há outro link na seção Endereço para análise manual.',
        44:'Resumo contém hospital e ZPH, sem ALVO. Link do endereço também é usado como rota DGPC–DROP OFF. Coordenadas escritas no endereço preservadas na evidência, sem atribuição automática.',
        69:'Documento reúne dez pessoas em endereços distintos. Fora da carga automática.'
    }
    for index,r in enumerate(records,1):
        point=points.get(r['referencia']); query=api.get(r['referencia'])
        r['geolocalizacao']={'ponto':point,'consultaApi':query}
        if r.get('confirmacaoUsuario',{}).get('campos',{}).get('Latitude') is not None:
            r['geolocalizacao']['status']='COORDENADAS CONFIRMADAS PELO USUÁRIO EM 13/12/2026'
            if not r['pendencias']:r['status']='EXTRAÍDO — COORDENADAS PREENCHIDAS'
        elif point and point['status']=='coordenadas_do_ponto' and point['link']==r['proposta']['Link_Endereco_Alvo'] and (not r['foraCargaMultiendereco'] or r.get('confirmacaoUsuario')):
            lat=point['resultado']['Latitude'];lon=point['resultado']['Longitude']
            assert -90<=lat<=90 and -180<=lon<=180
            r['proposta'].update(Latitude=lat,Longitude=lon)
            r['proposta'].setdefault('Referencia',r['proposta']['Endereco'])
            r['geolocalizacao']['status']='COORDENADAS DO PONTO EXTRAÍDAS'
            if not r['pendencias']:r['status']='EXTRAÍDO — COORDENADAS PREENCHIDAS'
            if index==18:
                r['pendencias'].append('O ponto do link indica St. N QNN 5 nº 5, mas o texto informa Conjunto K, Casa 13. A API retornou centro genérico de QNN 5, descartado. Confirmar o link do imóvel.')
                r['status']='PENDENTE DE CONFERÊNCIA'
        else:
            reason=reasons.get(index,'Localização pendente: '+str((point or {}).get('motivo','consulta ainda não executada')))
            r['geolocalizacao'].update(status='PENDENTE DE LOCALIZAÇÃO',motivo=reason)
            r['pendencias'].append(reason)
            if not r['foraCargaMultiendereco']:r['status']='PENDENTE DE CONFERÊNCIA'
    records=[r for r in records if r['referencia'] not in EXCLUIDOS]
    totals=dict(documentos=len(records),alvosTranscritos=sum(len(r['alvos']) for r in records),status=dict(Counter(r['status'] for r in records)),comLinkAlvoUnico=sum(bool(r['proposta']['Link_Endereco_Alvo']) for r in records),comCoordenadas=sum(r['proposta']['Latitude'] is not None for r in records),semCoordenadas=sum(r['proposta']['Latitude'] is None for r in records))
    payload=dict(planilha=str(workbook),sha256Planilha=before,etapa='Extração textual e geolocalização dos pontos ALVO',resumo=totals,registros=records)
    (out/'Consolidacao_Planejamentos_SOE_II.json').write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding='utf8')
    report=['CONSOLIDAÇÃO — PLANEJAMENTOS SOE II — EXTRAÇÃO E GEOLOCALIZAÇÃO','', 'Fonte: '+str(workbook),'SHA-256: '+before,'Recorte de 87 documentos SOE II. O documento completo em etl-lote-completo-20261212 inclui também os 36 SOR.','Sem fotos, operadores ou viaturas. Sem migrations ou alterações no banco.','Texto obtido pelo conector do Drive; não houve conferência visual integral dos originais.','Campos ausentes permanecem vazios. Filiação sem rótulos não é atribuída por suposição.','Coordenadas extraídas do ponto explícito ALVO. API consultada quando necessário; resultados genéricos não confirmados ficam como candidatos. Sem geocodificação reversa.','Nenhum centro de câmera, ponto de ZPH, desembarque ou rota foi usado como endereço do alvo.','Coordenadas preenchidas não significam aprovação das demais informações do registro.','Observações da aba ControleETL foram preservadas como dados de conferência.','', 'RESUMO',json.dumps(totals,ensure_ascii=False,indent=2),'','ÍNDICE DE CONFERÊNCIA']
    for r in records:
        report.append(r['referencia']+' | '+r['nomeArquivo']+' | '+r['status'])
        report.extend('  - '+x for x in r['pendencias'])
        if r['controlePlanilha'].get('Observacoes'): report.append('  - Planilha: '+r['controlePlanilha']['Observacoes'])
    for r in records:
        report+=['','='*90,r['referencia']+' — '+r['nomeArquivo'],'Status: '+r['status'],'Arquivo: '+r['linkArquivoOrigem'],'','INFORMAÇÕES PRELIMINARES / ENDEREÇO']
        report.extend(k+': '+('' if v is None else str(v)) for k,v in r['proposta'].items())
        report+=['','ALVOS — '+str(len(r['alvos']))+' registro(s) transcrito(s)']
        for j,a in enumerate(r['alvos'],1):
            report.append('Alvo '+str(j))
            report.extend('  '+k+': '+str(v or '') for k,v in a.items() if k!='Evidencia')
        report+=['','PENDÊNCIAS']+(r['pendencias'] or ['Nenhuma divergência textual detectada; geolocalização ainda não executada.'])
        report+=['','OBSERVAÇÕES']+r['observacoes']+[r['controlePlanilha'].get('Observacoes') or '']
        report+=['','CANDIDATOS DE LINK DO ENDEREÇO (não substituem automaticamente o ALVO do resumo)']+r['linksEndereco']
        report+=['','GEOLOCALIZAÇÃO E RASTREABILIDADE',json.dumps(r['geolocalizacao'],ensure_ascii=False,indent=2)]
        if r.get('confirmacaoUsuario'):report+=['CONFIRMAÇÃO DO USUÁRIO',json.dumps(r['confirmacaoUsuario'],ensure_ascii=False,indent=2)]
        report+=['','VALORES ORIGINAIS DA PLANILHA',json.dumps(r['planilha'],ensure_ascii=False,indent=2),'','EVIDÊNCIAS TEXTUAIS']
        for k,v in r['evidencias'].items():
            if v: report += ['['+k+']',v]
    report=[line.replace('Recorte de 87 documentos SOE II.', 'Recorte de 86 documentos SOE II após exclusão solicitada em 13/12/2026.') for line in report]
    (out/'Consolidacao_Planejamentos_SOE_II.txt').write_text('\n'.join(report)+'\n',encoding='utf8')
    pending=['PENDÊNCIAS DE LOCALIZAÇÃO — SOE II','Coordenadas não preenchidas; não substituir por ponto de apoio, rota ou câmera.','']
    if not any(r['proposta']['Latitude'] is None for r in records):pending.append('Nenhum registro ativo está sem latitude/longitude. Persistem as demais ressalvas de conferência e liberação da carga.')
    for r in records:
        if r['proposta']['Latitude'] is None:
            pending += [r['referencia']+' — '+r['nomeArquivo'],r['linkArquivoOrigem'],r['geolocalizacao']['motivo'],'Endereço: '+str(r['proposta']['Endereco'] or ''),'Links ALVO: '+str(r['linksAlvoResumo']),'Candidatos na seção Endereço: '+str(r['linksEndereco']),'']
    pending+=['PONTO EXTRAÍDO COM DIVERGÊNCIA DE ENDEREÇO','SOEII-018: confirmar o link do imóvel. Coordenadas preservam o ponto do link, não o centro genérico retornado pela API.']
    (out/'Pendencias_Localizacao.txt').write_text('\n'.join(pending)+'\n',encoding='utf8')
    assert hashlib.sha256(workbook.read_bytes()).hexdigest()==before
    assert len({r['referencia'] for r in records})==len(records)
    print(json.dumps(totals,ensure_ascii=False,indent=2))

if __name__=='__main__':
    ap=argparse.ArgumentParser()
    ap.add_argument('--planilha',type=Path,default=Path(r'C:\Users\engno\Desktop\ETL SOE II.xlsx'))
    ap.add_argument('--saida',type=Path,default=Path('artifacts/etl-soe-ii-20261211'))
    args=ap.parse_args(); run(args.planilha,args.saida)
