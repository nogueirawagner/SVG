"""ETL textual offline: não abre imagens, não consulta API nem banco."""
import json, re, unicodedata, hashlib, html
from pathlib import Path
from collections import defaultdict, Counter
from datetime import datetime

def normalizar(s):
    return re.sub(r'\s+', ' ', ''.join(c for c in unicodedata.normalize('NFD', s) if not unicodedata.combining(c))).strip().lower()

def heading(text):
    n=normalizar(text)
    if len(n)>130 or 'conteudo:' in n: return None
    n=re.sub(r'^[\d.\s)\-•]+','',n)
    if re.match(r'(informacoes preliminares|introducao)\s*:?',n): return 'preliminares'
    if re.match(r'identificacao\b',n): return 'alvos'
    if re.match(r'endereco',n) and 'estadia' not in n: return 'endereco'
    if re.match(r'(resumo das localiza|localizacoes\s*:|localizacao\s*:)',n): return 'localizacoes'
    if re.match(r'(quadro de fun|divisao das equipes)',n): return 'funcoes'
    if re.match(r'(imagens\b|visao geral|aproximacao|alvo frente|figure?\s+\d)',n): return 'imagens'
    if re.match(r'(quadro de horario|comunicac|peculiaridade|aph\b|medidas |resumo das rotas|rotas\s*:|endereco da estadia|casa do pino|pino\s*:)',n): return 'fora_escopo'
    return None

def sections(d):
    out=defaultdict(list);state='cabecalho';block_section={}
    for b in d['blocos']:
        if b.get('parte','word/document.xml')!='word/document.xml': continue
        for line in b['texto'].splitlines():
            if not line.strip(): continue
            if 'conteudo:' in normalizar(line): continue
            h=None if state=='localizacoes' and 'http' in line else heading(line)
            if h: state=h
            out[state].append({'texto':re.sub(r'[ \t]+',' ',line.strip()),'bloco':b['indice'],'pagina':b.get('pagina')})
        block_section[b['indice']]=state
    return dict(out),block_section

def evidence(value, source, status='extraido_texto'):
    return {'valor':value,'status':status,'evidencias':source if isinstance(source,list) else [source]}

def one(values):
    unique={}
    for value,source in values:
        if value is not None and value!='': unique.setdefault(str(value),[value,[]])[1].append(source)
    if not unique: return evidence(None,[],'nao_informado')
    if len(unique)==1:
        value,sources=next(iter(unique.values()));return evidence(value,sources)
    return {'valor':None,'status':'conflito','alternativas':[evidence(v,s) for v,s in unique.values()]}

def cpf_valido(value):
    c=re.sub(r'\D','',value or '')
    if len(c)!=11 or len(set(c))==1:return False
    return all(int(c[k])==((sum(int(c[i])*(k+1-i) for i in range(k))*10)%11)%10 for k in (9,10))

def campos(d,secs):
    prelim=secs.get('preliminares',[])
    fields={}
    fields['OrdemServico']=one([(m.group(1).strip(' .;–-'),l) for l in prelim if (m:=re.search(r'Ordem\s+de\s+Servi[cç]o\s*(?:n[º°o.\s]*)?\s*([0-9Xx?/][\w./-]*)',l['texto'],re.I))])
    if fields['OrdemServico']['valor'] and re.search(r'^0(?:/|$)|^/|^[º°]$|xyz|xxx|\?',fields['OrdemServico']['valor'],re.I):fields['OrdemServico']['status']='placeholder'
    fields['UnidadeApoio']=one([(m.group(1).strip(' .;–-'),l) for l in prelim if (m:=re.search(r'opera[cç][aã]o\s+de\s+apoio\s+(?:à|a|ao|aos)\s+(.+?)(?:,|\s+(?:em|para)\s|\s+[–—-]\s|$)',l['texto'],re.I))])
    fields['NumeroMBA']=one([(m.group(1).strip(),l) for l in prelim if (m:=re.search(r'(?:n[º°o.]*)\s*(?:do\s+)?MBA\s*:\s*(.*)',l['texto'],re.I))])
    for code,term in [('MBA','busca e apreensao'),('MP','prisao')]:
        matches=[]
        for l in prelim:
            n=normalizar(l['texto'])
            if 'cumprimento' not in n and 'mandado' not in n:continue
            mark=re.search(r'\(\s*([xX]?)\s*\)\s*'+code+r'\b',l['texto'])
            if mark:matches.append((bool(mark.group(1)),l))
            elif re.search(r'\b'+code.lower()+r'\b',n) or term in n:matches.append((True,l))
            elif 'somente' in n and ('busca e apreensao' in n or 'prisao' in n):matches.append((False,l))
        fields[code]=one(matches)
    fields['DataOperacao']=one([(m.group(1),l) for l in prelim if (m:=re.search(r'\bem\s+(\d{1,2}/\d{1,2}/\d{2,4})',l['texto'],re.I))])
    address=[]
    for l in secs.get('endereco',[]):
        if 'http' in l['texto'] or re.search(r'localiza[cç][aã]o.*final|^\s*pino',l['texto'],re.I):continue
        if heading(l['texto']):
            if re.match(r'^\d*[. ]*ENDERE[CÇ]O\s*:\s*\S',l['texto'],re.I):
                address.append({**l,'texto':l['texto'].split(':',1)[1].strip()})
            continue
        address.append(l)
    fields['Endereco']=evidence('\n'.join(l['texto'] for l in address) or None,address,'extraido_texto' if address else 'nao_informado')
    candidates=[]
    for line in secs.get('localizacoes',[]):
        if not re.match(r'^[\s•*\-]*(?:CASA\s+|LOCALIZA[CÇ][AÃ]O\s+(?:DO\s+)?)?ALVO(?:\s*(?:\d+|ALFA|BRAVO|\([^)]*\)|/\s*DROP\s*OFF))?\s*[:–-]',line['texto'],re.I):continue
        urls=re.findall(r'https?://[^\s<>"|]+',line['texto'])
        if d['tipo']!='application/pdf':urls+= [x['url'] for x in d['links'] if x.get('bloco')==line['bloco']]
        for url in set(urls):candidates.append((url.rstrip('.,;)'),line))
    fields['Link_Endereco_Alvo']=one(candidates)
    return fields

ROOT = Path('artifacts/etl-planejamentos')
OUT = Path('artifacts/etl-simplificado-20261203')

# Nomes transcritos da seção de identificação (não do nome do arquivo).
# OCR permanece explicitamente não conferido; nomes ilegíveis não são completados.
NOMES = {
 'D003':['PEDRO HENRIQUE DA SILVA SALES'], 'D004':['PEDRO HENRIQUE DA SILVA SALES'],
 'D007':['GUILHERME BATISTA RODRIGUES CARDOSO','RUTH ALVES GARCIA'], 'D008':['GUILHERME BATISTA RODRIGUES CARDOSO','RUTH ALVES GARCIA'],
 'D011':['GABRIEL HENRIQUE ALVES DUQUE','LUIZ MIGUEL ALVES MARQUES'], 'D014':['SÉRGIO MACIEL PINHEIRO'],
 'D015':['HEITOR GRAMACHO OLIVEIRA DOS SANTOS'], 'D016':['THIAGO DA SILVA RODRIGUES'],
 'D018':['HUGO LEONARDO GONZALLES LOPES'], 'D019':['HUGO LEONARDO GONZALLES LOPES'],
 'D020':['GILMAR CORREA DE OLIVEIRA'], 'D021':['MAYKSSON MILLER CANTANHEDE SILVA'], 'D022':['MAYKSSON MILLER CANTANHEDE SILVA'], 'D023':['MAYKSSON MILLER CANTANHÊDE SILVA'],
 'D024':['DAMIÃO JORGE CARVALHO DE MELO'], 'D025':['WANDERSON FERNANDO DA COSTA'], 'D026':['WANDERSON FERNANDO DA COSTA'],
 'D027':['LUCAS FELIPE PEREIRA'], 'D028':['LUCAS FELIPE PEREIRA'], 'D029':['MAXSUEL DA SILVA SANTOS'],
 'D030':['FELIPE GUSTAVO CARDOSO DA CONCEIÇÃO','ALEXANDRE CARDOSO DA CONCEIÇÃO'],
 'D031':['VANDERCI PEREIRA DE SOUZA'], 'D032':['VANDERCI PEREIRA DE SOUZA'],
 'D033':['JEOVA LOPES DA CRUZ'], 'D034':['JEOVA LOPES DA CRUZ'],
 'D035':['Maicon William de Oliveira Araújo'], 'D036':['Maicon William de Oliveira Araújo'],
 'D037':['João Vitor Esteves Soares'], 'D038':['João Vitor Esteves Soares'],
 'D041':['Ronaldo de Oliveira','Pedro Henrique Viegas de Oliveira','Paulo Vitor Viegas de Oliveira'],
 'D043':[], 'D044':[], 'D045':['Jonilson Santana de Oliveira'], 'D046':['Jonilson Santana de Oliveira'], 'D047':['Jonilson Santana de Oliveira'],
 'D048':['RHAMYNNE SCHINYDER ARAUJO BANGUIS'], 'D049':['JONATHAN LOPES FONTENELE'], 'D050':['JONATHAN LOPES FONTENELE'],
 'D051':['MATHEUS CARVALHO SANDES'], 'D053':['PHILIPE MOREIRA DE FREITAS','KAUE RODRIGUES BORGES'],
 'D054':['ELIAS JOSÉ GONCALVES'], 'D055':['ELIAS JOSÉ GONCALVES'],
 'D056':['RUBEM LINO RAMOS'], 'D057':['RUBEM LINO RAMOS'], 'D058':['RAFAEL MONTEIRO QUARESMA'],
 'D059':['RAFAEL MONTEIRO QUARESMA','RAYANE RODRIGUES SILVA'], 'D060':['RAFAEL MONTEIRO QUARESMA','RAYANE RODRIGUES SILVA'],
 'D061':['JAIRO SOARES SANTANA NETO'], 'D062':['ANDRE CHRISTIAN ALVES DA SILVA'], 'D063':['ANDRE CHRISTIAN ALVES DA SILVA'],
 'D064':['WILLIAM SILVA MIRANDA'], 'D070':['Erick Ricardo'], 'D071':['Erick Ricardo'],
 'D076':['WERLEY ALMEIDA DA SILVA','CLEIANE ALMEIDA DA SILVA'], 'D077':['WERLEY ALMEIDA DA SILVA','CLEIANE ALMEIDA DA SILVA'], 'D078':['WERLEY ALMEIDA DA SILVA','CLEIANE ALMEIDA DA SILVA'],
 'D079':['WILLIAM LIMA DA COSTA JUNIOR'], 'D080':['NAYARA PEREIRA NETO','RODRIGO ALVES LIMA'],
 'D083':['ELIEL COUTO FRANCO'], 'D084':['Charles Wilker da Silva Moreira'], 'D085':['Charles Wilker da Silva Moreira'],
 'D086':['ARLAN COTRIM DOS SANTOS'], 'D087':['ARLAN COTRIM DOS SANTOS'], 'D088':['GILMAR THIAGO DIAS DE SOUSA'],
 'D089':['ELIELSON ALVES DA SILVA'], 'D090':['ELIELSON ALVES DA SILVA'],
 'D091':['Ana Carolina de Jesus Silva'], 'D092':['Ana Carolina de Jesus Silva']
}

def data_iso(text):
    meses={'jan':1,'fev':2,'mar':3,'abr':4,'mai':5,'jun':6,'jul':7,'ago':8,'set':9,'out':10,'nov':11,'dez':12}
    n=normalizar(text)
    m=re.search(r'\b(\d{1,2})[./ -]+(\d{1,2}|[a-z]+)[./ -]+(\d{4}|\d{2})\b',n)
    if not m:return None
    dia,mes,ano=m.groups();mes=int(mes) if mes.isdigit() else meses.get(mes[:3])
    if not mes:return None
    try:return datetime(int(ano)+(2000 if len(ano)==2 else 0),mes,int(dia)).date().isoformat()
    except ValueError:return None

def limpar(text):
    return re.sub(r'^[\s•➔→🡪*–-]+','',text).strip()

def alvos_extraidos(ref, texto, ocr):
    fonte='\n'.join(texto+ocr)
    nomes=NOMES.get(ref,[])
    result=[]
    for i,nome in enumerate(nomes):
        # Só associa documentos a uma pessoa quando há um único alvo ou um trecho delimitado.
        trecho=fonte if len(nomes)==1 else ''
        if len(nomes)>1:
            chunks=[x for x in ocr if normalizar(nome) in normalizar(x)]
            if len(chunks)==1:trecho=chunks[0]
            elif nome in fonte:
                trecho=fonte.split(nome,1)[1]
                for outro in nomes:
                    if outro!=nome:trecho=trecho.split(outro,1)[0]
        a={k:None for k in ['Nome','Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento']}
        a['Nome']=nome
        patterns={
          'CPF':r'\bCPF\s*(?:n[ºo.]*)?\s*:?\s*(\d[\d. -]{9,17}\d)',
          'RG':r'(?:\bRG|Registro Geral|Identidade)\s*(?:n[ºo°.]*\s*)?:?\s*([\d.]+(?:\s*/?\s*SSP[ /-]*[A-Z]{2})?)',
          'NomeMae':r'(?:Nome da\s+)?Mãe\s*:\s*([^:\n]+?)(?=\s+(?:Pai|Nome do Pai|RG|CPF|D\.N\.|Data|Identidade)\s*:|$|\n)',
          'NomePai':r'(?:Nome do\s+)?Pai\s*:\s*([^:\n]+?)(?=\s+(?:Mãe|Nome da Mãe|RG|CPF|D\.N\.|Data|Identidade)\s*:|$|\n)',
          'Alcunha':r'(?:vulgo|alcunha)\s*:?\s*["“]?([^"”\n,]+?)(?=["”]|\s+(?:Data|Função|Nome|D\.?N\.?|CPF)|$)',
          'DataNascimento':r'(?:D\.?\s*N\.?|Data de Nascimento|Data Nascimento|Dt\. Nascimento|nascid[oa](?:\(a\))? (?:aos|em))\s*:?\s*(\d{1,2}/\d{1,2}/\d{4})'
        }
        for k,pat in patterns.items():
            hits=list(dict.fromkeys(m.group(1).strip(' .;•') for m in re.finditer(pat,trecho,re.I)))
            if len(hits)==1:a[k]=hits[0]
        for k in ['NomeMae','NomePai']:
            if a[k] and (re.search(r'[\d;\\/]',a[k]) or normalizar(a[k]) in ['nome do','nome da','nao informado']):a[k]=None
        # Se rótulos e valores foram separados pelo OCR, conserva somente a transcrição.
        if ref in ['D003','D004']:a['NomePai']=None
        if ref in ['D070','D071']:a['Alcunha']='BUGAI'
        if ref in ['D089','D090']:a['RG']='1669006'
        if ref=='D061':a['DataNascimento']='02/08/1996'
        a['status']='texto_extraido' if any(normalizar(nome) in normalizar(t) for t in texto) else 'ocr_nao_conferido'
        a['pendencias']=[]
        if a['CPF'] and not cpf_valido(a['CPF']):a['pendencias'].append('CPF não passou na validação dos dígitos; conferir, não corrigir automaticamente.')
        if a['status']=='ocr_nao_conferido':a['pendencias'].append('Transcrição OCR a conferir no original; nenhum retrato foi utilizado.')
        elif ocr:a['pendencias'].append('Há transcrição OCR complementar; conferir os campos adicionais no original.')
        result.append(a)
    return result

def run():
    OUT.mkdir(exist_ok=True,parents=True)
    docs=json.loads((ROOT/'documentos-unicos.json').read_text(encoding='utf-8'))
    antigos={d['referencia']:d for d in json.loads((ROOT/'essenciais-extraidos.json').read_text(encoding='utf-8'))['documentos']}
    inventario=json.loads((OUT/'inventario-drive.json').read_text(encoding='utf-8'))['arquivos']
    current={x['id']:x for x in inventario}
    registros=[];complementos=[]
    for d in docs:
        ref=d['referencia'];s,_=sections(d)
        if ref not in antigos and ref not in ['D040','D051']:
            complementos.append({'referencia':ref,'nome':d['nome'],'fontes':d['fontesIdenticas'],'motivo':'Documento complementar; não será criado planejamento separado.','texto': '\n'.join(b['texto'] for b in d['blocos']) if ref in ['D001','D002','D073'] else None})
            continue
        a=antigos.get(ref,{})
        fields=a.get('campos') or campos(d,s)
        fields=json.loads(json.dumps(fields))
        texto=[x['texto'] for x in s.get('alvos',[])]
        ocr=[x['texto'] for x in a.get('identificacaoOCR',[]) if x['texto'].strip()]
        bruto='\n'.join(b['texto'] for b in d['blocos'] if b.get('parte','word/document.xml')=='word/document.xml')
        prelim=s.get('preliminares',[])
        pend=[]
        # Usa a data das informações preliminares; na ausência, o título DENTRO do documento.
        data=data_iso(fields['DataOperacao']['valor'] or '')
        cabecalho=bruto.split('Conteúdo:',1)[0].split('1. INTRODU',1)[0].split('1. INFORMA',1)[0]
        data_capa=data_iso(cabecalho)
        if not data and data_capa:
            data=data_capa
            fields['DataOperacao']=evidence(data,[{'texto':re.sub(r'\s+',' ',cabecalho).strip(),'origem':'titulo_no_conteudo'}])
        if data_capa and data and data!=data_capa:pend.append('Data da capa diverge das preliminares; adotada a data das preliminares. Conferir documento.')
        data_nome=data_iso(d['nome'])
        if data_nome and data and data_nome!=data:pend.append('Data do nome do arquivo diverge; mantida exclusivamente a data do conteúdo.')
        if not data:pend.append('Data da operação não identificada no conteúdo.')
        for k,v in fields.items():
            if v.get('status') in ['placeholder','conflito']:pend.append(k+': '+v['status']+'; não preencher automaticamente.')
            if v.get('status')=='placeholder':v['valor']=None
        # Corrige invasão de seções em textos extraídos de PDF, mantendo a evidência original.
        endereco=fields['Endereco'].get('valor') or ''
        linhas=[]
        for l in endereco.splitlines():
            if re.search(r'OPER\.|ENTRADA.*FUN|fotos acima|CASA DO PINO|PLANO DE APROX|IMAGEM RESID|LAYOUT|NAYARA|CPF:|RODRIGO',l,re.I):break
            if limpar(l):linhas.append(limpar(l))
        fields['Endereco']['valor']=' '.join(linhas) or None
        # Links da seção de endereço são evidência de conflito, nunca substituição silenciosa do resumo.
        links_end=[]
        for l in s.get('endereco',[]):
            if re.search(r'localiza[cç]|https?://',l['texto'],re.I) and not re.search(r'pino|desemb|hospital',l['texto'],re.I):
                links_end.extend(re.findall(r'https?://[^\s<>"|]+',l['texto']))
        links_end=list(dict.fromkeys(x.rstrip('.,;)') for x in links_end))
        link=fields['Link_Endereco_Alvo'].get('valor')
        evidencias_link=' '.join(e.get('texto','') for e in fields['Link_Endereco_Alvo'].get('evidencias',[]))
        if link and re.search(r'ZPH|apoio a[eé]reo|desemb|drop\s*off|rota|hospital|pino',evidencias_link,re.I):
            pend.append('Origem do link ambígua ou fora do endereço exclusivo do alvo; análise manual, sem consulta automática.')
        if link and any(x!=link for x in links_end):pend.append('Link do resumo diverge do link na seção de endereço; conferir antes da API.')
        if not link:pend.append('Link único do ALVO no Resumo das Localizações não identificado; conferir os links candidatos.')
        multi=ref in ['D053','D083']
        if multi:pend.append('Excluído: conteúdo menciona atuação em múltiplos endereços.')
        if ref in ['D062','D063']:pend.append('Dossiê complementar contém múltiplos endereços; confirmar se este planejamento limita a atuação a um endereço.')
        if ref=='D080':texto+=bruto.split('NAYARA PEREIRA NETO',1)[1].split('4. IMAGENS',1)[0].splitlines() if 'NAYARA PEREIRA NETO' in bruto else [];texto.insert(0,'NAYARA PEREIRA NETO')
        alvos=alvos_extraidos(ref,texto,ocr)
        if ref in ['D003','D004']:
            apoio=next(x for x in docs if x['referencia']=='D001')
            apoio_texto='\n'.join(b['texto'] for b in apoio['blocos'])
            if '000.957.251-13' in apoio_texto:
                alvos[0].update({'NomePai':'Deusvan Sales da Costa','Alcunha':'CABRON'})
                pend.append('Pai e alcunha recuperados do texto nativo do complemento D001, com mesmo CPF. Conferir vínculo entre fontes.')
        if ref in ['D049','D050']:
            fields['MBA']=evidence(True,[{'texto':'Não há MP. Apenas MBA.','origem':'identificacao'}]);fields['MP']=evidence(False,[{'texto':'Não há MP. Apenas MBA.','origem':'identificacao'}])
        if ref in ['D084','D085']:
            fields['MBA']=evidence(True,[{'texto':'Não existe MP, apenas MBA.','origem':'peculiaridades'}]);fields['MP']=evidence(False,[{'texto':'Não existe MP, apenas MBA.','origem':'peculiaridades'}])
        if ref=='D088':
            fields['MBA']=evidence(False,[{'texto':'Não tem MBA, apenas MP.','origem':'peculiaridades'}]);fields['MP']=evidence(True,[{'texto':'Não tem MBA, apenas MP.','origem':'peculiaridades'}])
        if not alvos:pend.append('Identificação do alvo não estruturada; conferir transcrição e documento original.')
        if any(x['status']=='ocr_nao_conferido' for x in alvos):pend.append('Há dados de alvo provenientes de OCR não conferido.')
        if not fields['Endereco'].get('valor'):pend.append('Endereço textual ausente; conferir original e retorno da API na etapa 2.')
        # Horário somente das preliminares: nunca transforma briefing/saída em horário do apoio.
        horas=[]
        for l in prelim:
            m=re.search(r'\bàs\s*(\d{1,2})\s*[:h]\s*(\d{2})',l['texto'],re.I)
            if m and int(m[1])<24 and int(m[2])<60:horas.append(f'{int(m[1]):02}:{m[2]}')
        hora=horas[0] if len(set(horas))==1 else None
        if not hora:pend.append('Horário do apoio não informado nas preliminares; não usar 00:00 como dado real.')
        fontes=d['fontesIdenticas']
        for f in fontes:
            if f['id'] not in current:raise ValueError('Fonte ausente no inventário atual: '+f['id'])
        registros.append({'referencia':ref,'nomeArquivo':d['nome'],'pasta':d['pasta'],'sha256':d['sha256'],'fontes':fontes,'excluidoMultiplosEnderecos':multi,'dataConteudo':data,'horaApoio':hora,'campos':fields,'alvos':alvos,'textoPreliminares':[x['texto'] for x in prelim],'textoIdentificacao':texto,'textoOCRNaoConferido':ocr,'linksAlternativosEndereco':links_end,'pendencias':pend,'Referencia':None,'Latitude':None,'Longitude':None,'aprovadoParaCarga':False})
    grupos=defaultdict(list)
    for d in registros:
        k=(d['dataConteudo'],d['campos']['OrdemServico'].get('valor'),d['campos']['UnidadeApoio'].get('valor'),d['campos']['Link_Endereco_Alvo'].get('valor'))
        if k[0] and k[-1]:grupos[k].append(d)
    for grupo in grupos.values():
        if len(grupo)>1:
            refs=', '.join(x['referencia'] for x in grupo)
            for d in grupo:d['pendencias'].append('Possível versão do mesmo planejamento: '+refs+'. Não importar todas sem conferência.')
    resumo={'documentosOrigem':119,'conteudosDistintos':len(docs),'registrosPlanejamento':len(registros),'complementos':len(complementos),'excluidosMultiplosEnderecos':sum(d['excluidoMultiplosEnderecos'] for d in registros),'comLinkResumo':sum(bool(d['campos']['Link_Endereco_Alvo'].get('valor')) for d in registros),'comAlvosEstruturados':sum(bool(d['alvos']) for d in registros),'dataConferenciaInventario':'2026-12-03'}
    payload={'etapa':1,'escopo':'Somente texto. Sem imagens, operadores, viaturas ou consultas à API.','geocodificacaoReversaPermitida':False,'secao':'SOR','criadorMatricula':'17213215','resumo':resumo,'documentos':registros,'complementos':complementos}
    (OUT/'etapa1.json').write_text(json.dumps(payload,ensure_ascii=False,indent=2),encoding='utf-8')
    linhas=['ETL — PLANEJAMENTO SIMPLIFICADO — ETAPA 1','Conferência textual — 03/12/2026','Nenhum registro aprovado para carga nesta etapa. OCR e versões exigem conferência.',json.dumps(resumo,ensure_ascii=False), 'Seção: SOR | Criador: matrícula 17213215 (resolver ID na base de destino).','Referência, latitude e longitude serão obtidas somente na etapa 2 pela API.']
    for d in registros:
        linhas+=['','='*80,d['referencia']+' — '+d['nomeArquivo'],'Pasta: '+d['pasta'],'Situação: '+('EXCLUÍDO — MÚLTIPLOS ENDEREÇOS' if d['excluidoMultiplosEnderecos'] else 'PENDENTE DE CONFERÊNCIA'),'Data do conteúdo: '+str(d['dataConteudo'] or 'NÃO IDENTIFICADA'),'Hora do apoio: '+str(d['horaApoio'] or 'NÃO INFORMADA')]
        for k,v in d['campos'].items():
            val=v.get('valor');linhas.append(k+': '+('NÃO INFORMADO' if val is None else ('Sim' if val is True else 'Não' if val is False else str(val))))
            if v.get('alternativas'):linhas.append('Alternativas: '+json.dumps(v['alternativas'],ensure_ascii=False))
        linhas+=['ALVOS']
        for i,a in enumerate(d['alvos'],1):
            linhas.append('Alvo '+str(i)+' ['+a['status']+']')
            for k in ['Nome','Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento']:linhas.append('  '+k+': '+str(a.get(k) or 'NÃO INFORMADO / CONFERIR TRANSCRIÇÃO'))
            linhas+=a['pendencias']
        linhas+=['TRANSCRIÇÃO DAS PRELIMINARES (evidência):',*d['textoPreliminares'],'TRANSCRIÇÃO DA IDENTIFICAÇÃO (evidência):',*d['textoIdentificacao'],'OCR ANTERIOR — NÃO CONFERIDO (somente texto):',*d['textoOCRNaoConferido'],'LINKS CANDIDATOS NA SEÇÃO DE ENDEREÇO:',*d['linksAlternativosEndereco'],'PENDÊNCIAS:',*['- '+p for p in d['pendencias']],'FONTES:',*[f['nome']+' | '+f['url'] for f in d['fontes']]]
    linhas+=['','DOCUMENTOS COMPLEMENTARES — NÃO GERAR PLANEJAMENTO SEPARADO']
    for c in complementos:
        linhas+=[c['referencia']+' — '+c['nome'],c['motivo'],*[f['url'] for f in c['fontes']]]
        if c['texto']:linhas+=['Texto complementar (não associado automaticamente):',c['texto']]
    texto='\n'.join(linhas)+'\n'
    (OUT/'Etapa-1-Conferencia.txt').write_text(texto,encoding='utf-8-sig')
    (OUT/'Etapa-1-Conferencia.html').write_text('<!doctype html><html lang="pt-BR"><meta charset="utf-8"><title>ETL — Etapa 1</title><style>body{max-width:1050px;margin:40px auto;padding:20px;font:16px/1.5 system-ui;color:#17283c}pre{white-space:pre-wrap;overflow-wrap:anywhere;font:inherit}h1{color:#123b61}@media print{body{margin:0}}</style><h1>Planejamentos — conferência textual</h1><pre>'+html.escape(texto)+'</pre></html>',encoding='utf-8')
    print(json.dumps(resumo,ensure_ascii=False))

if __name__=='__main__':run()
