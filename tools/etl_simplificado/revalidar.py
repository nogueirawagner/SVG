"""Regras de conferência de 05/12/2026. Offline, sem API, imagens ou banco."""
import json, re, html
from collections import Counter, defaultdict
from pathlib import Path
from urllib.parse import urlsplit, unquote_plus, parse_qs
from etapa1 import data_iso, normalizar, sections, campos

ROOT=Path('artifacts/etl-simplificado-20261203')
doc=json.loads((ROOT/'etapa2.json').read_text(encoding='utf-8'))
originais={d['referencia']:d for d in json.loads(Path('artifacts/etl-planejamentos/essenciais-extraidos.json').read_text(encoding='utf-8'))['documentos']}
historico={d['url']:d for d in json.loads(Path('artifacts/etl-planejamentos/coordenadas.json').read_text(encoding='utf-8'))}
documentos_fonte={d['referencia']:d for d in json.loads(Path('artifacts/etl-planejamentos/documentos-unicos.json').read_text(encoding='utf-8'))}
cache_api=json.loads((ROOT/'api-cache.json').read_text(encoding='utf-8'))
NUM=r'[+-]?\d{1,3}(?:\.\d+)?'
def aponta_coordenada(url):
    u=urlsplit(url); valores=[]
    for k in ['q','query']:valores+=parse_qs(u.query).get(k,[])
    m=re.search(r'/maps/(?:place|search)/([^/]+)',u.path)
    if m:valores.append(unquote_plus(m[1]))
    # Não usa @lat,long (centro da câmera) nem os números de um estabelecimento.
    return any(re.fullmatch(r'\s*'+NUM+r'\s*,\s*'+NUM+r'\s*',v) or re.fullmatch(r'''\s*\d{1,3}°\s*\d{1,2}'\s*[\d.]+["″]?\s*[NS]\s+\d{1,3}°\s*\d{1,2}'\s*[\d.]+["″]?\s*[EWOL]\s*''',v,re.I) for v in valores)
def norm_end(s):return re.sub(r'[^a-z0-9]','',normalizar(s or ''))
def v(x,k):return x['campos'].get(k,{}).get('valor')
for x in doc['documentos']:
    x['pendenciasAnteriores']=x['pendencias'];x['pendencias']=[];x['regrasAplicadas']=[]
    p=x['pendencias'];regras=x['regrasAplicadas'];prelim=x.get('textoPreliminares',[])
    fonte=documentos_fonte[x['referencia']]
    secoes,_=sections(fonte)
    link_reconferido=campos(fonte,secoes)['Link_Endereco_Alvo']
    x['campos']['Link_Endereco_Alvo']=link_reconferido
    retorno_link=cache_api.get(link_reconferido.get('valor'))
    if retorno_link:
        x['consultaMaps']=retorno_link
        for campo_api in ['Referencia','Latitude','Longitude']:
            x[campo_api]=retorno_link.get(campo_api)
    regras.append('Link reconferido na seção Resumo das Localizações, rótulo ALVO; desembarque, PRPO e ZPH não são alternativas.')
    # Nunca adota a data do nome do arquivo ou da capa.
    datas=[]
    for linha in prelim:
        if re.search(r'opera[cç][aã]o|apoio|\bdata\b',linha,re.I):
            dt=data_iso(linha)
            if dt:datas.append(dt)
    datas=list(dict.fromkeys(datas))
    x['dataAnterior']=x['dataConteudo'];x['dataConteudo']=datas[0] if len(datas)==1 else None
    x['campos']['DataOperacao']={'valor':x['dataConteudo'],'origem':'informacoes_preliminares','candidatos':datas}
    if not x['dataConteudo']:p.append('Data ausente ou conflitante nas informações preliminares; não usar nome do arquivo nem capa.')
    else:regras.append('Data adotada exclusivamente das informações preliminares; divergência com nome/capa não bloqueia.')
    if not x['horaApoio']:
        bruto='\n'.join(b['texto'] for b in fonte['blocos'] if b.get('parte','word/document.xml')=='word/document.xml')
        titulos=list(re.finditer(r'^\s*(?:\d+[.\s–-]*)?QUADRO\s+(?:DE\s+)?HOR[ÁA]RIOS?\s*:?\s*$',bruto,re.I|re.M))
        trecho=bruto[titulos[-1].end():] if titulos else ''
        trecho=re.split(r'\b(?:COMUNICA[CÇ]|PECULIARIDADES|APH|MEDIDAS COMPLEMENTARES)',trecho,flags=re.I)[0]
        primeiro=re.search(r'(?<!\d)([01]?\d|2[0-3])\s*[:h]\s*([0-5]\d)(?!\d)',trecho,re.I)
        if primeiro:
            x['horaApoio']=f'{int(primeiro[1]):02}:{primeiro[2]}';x['horarioPadronizado']=False
            x['evidenciaHorario']=trecho[:primeiro.end()+100].strip()
            regras.append('Horário obtido do primeiro horário disponível no Quadro de Horários.')
        else:
            x['horaApoio']='05:00';x['horarioPadronizado']=True;regras.append('Sem horário identificável nas preliminares ou quadro: aplicado 05:00 por regra do usuário.')
    else:x['horarioPadronizado']=False
    if not v(x,'OrdemServico') or re.search(r'xxx|xyz|\?|^0(?:/|$)|^/',v(x,'OrdemServico'),re.I):
        x['campos']['OrdemServico']={'valor':'000','origem':'padrao_usuario'};regras.append('OS não preenchida: aplicado 000.')
    for campo,sigla in [('NumeroMBA','MBA'),('NumeroMP','MP')]:
        achados=[]
        for linha in prelim:
            m=re.search(r'N[º°o.]*(?:\s+do)?\s*'+sigla+r'\s*:\s*(.+)',linha,re.I)
            if m and re.search(r'\d',m[1]):achados.append(m[1].strip())
        existente=v(x,campo)
        valor=existente if existente and not re.search(r'xxx|xyz|\?',existente,re.I) else (achados[0] if len(set(achados))==1 else None)
        x['campos'][campo]={'valor':valor,'origem':'texto' if valor else 'em_branco_por_regra'}
    if not x['alvos']:
        x['alvos']=[{k:None for k in ['Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento']} | {'Nome':'DESCONHECIDO','status':'identificacao_provisoria_autorizada','pendencias':[],'naoVincularPorNome':True}]
        regras.append('Nome de alvo não extraído: criado item provisório DESCONHECIDO, exclusivo deste planejamento. Não é identidade confirmada.')
    for alvo in x['alvos']:
        if not alvo.get('Nome','').strip():alvo.update({'Nome':'DESCONHECIDO','naoVincularPorNome':True})
    if not v(x,'UnidadeApoio'):p.append('Unidade de apoio não identificada nas preliminares.')
    link=v(x,'Link_Endereco_Alvo')
    url=historico.get(link,{}).get('urlResolvida') or link or ''
    coordenada=bool(url and aponta_coordenada(url))
    x['linkApontaCoordenadas']=coordenada
    x['evidenciaTipoLink']={'urlDestino':url,'origem':'redirecionamento histórico preservado' if link in historico else 'link original','nenhumaCoordenadaImportada':True}
    rotulo=' '.join(e.get('texto','') for e in x['campos']['Link_Endereco_Alvo'].get('evidencias',[]))
    drop=bool(re.search(r'drop\s*off|desemb|ZPH|apoio a[eé]reo',rotulo,re.I))
    if coordenada:p.append('Link ALVO localizado no resumo. Destino por coordenadas não suportado pelo resolvedor atual/Places Text Search. Mantido manual, sem geocodificação reversa.')
    if drop:p.append('Drop-off/desembarque ou outra localização: não tratar como endereço do alvo. Preenchimento manual.')
    x['foraEtapasAutomaticas']=coordenada or drop or x['excluidoMultiplosEnderecos']
    if any('Link do resumo diverge' in s for s in x['pendenciasAnteriores']):p.append('Link do resumo diverge do endereço: conferir manualmente.')
    if x['referencia'] in ['D062','D063']:p.append('Confirmar endereço único: dossiê complementar contém múltiplos endereços.')
    retorno=x['consultaMaps']['status']=='retorno_api_pendente_conferencia' and x.get('Latitude') is not None and x.get('Longitude') is not None
    if not retorno:p.append('Sem retorno de latitude e longitude pela API.')
    if not v(x,'Endereco'):p.append('Endereço textual ausente no planejamento; não substituir automaticamente pelo endereço da API.')
    x['apiCompleta']=retorno
    x['aprovadoParaCarga']=False
    x['situacaoConferencia']='EXCLUÍDO — MÚLTIPLOS ENDEREÇOS' if x['excluidoMultiplosEnderecos'] else 'PENDENTE DE CONFERÊNCIA' if p else 'CONFERIDO — DADOS SUFICIENTES'
    x['aprovadoParaCarga']=x['situacaoConferencia']=='CONFERIDO — DADOS SUFICIENTES'
    x['registroPrincipal']=x['referencia']
    for i,a in enumerate(x['alvos'],1):a['indiceNoPlanejamento']=i

# Só consolida igualdade forte: mesma data das preliminares, endereço textual,
# conjunto completo de alvos, OS, unidade, hora e informações de mandado.
# Dias diferentes nunca são consolidados. Dados pessoais divergentes mantêm versões separadas.
grupos=defaultdict(list)
for x in doc['documentos']:
    if x['excluidoMultiplosEnderecos'] or not x['dataConteudo'] or not x['alvos'] or not norm_end(v(x,'Endereco')) or any(a['Nome']=='DESCONHECIDO' for a in x['alvos']):continue
    pessoas=tuple(sorted(tuple(normalizar(str(a.get(k) or '')) for k in ['Nome','Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento']) for a in x['alvos']))
    chave=(x['dataConteudo'],norm_end(v(x,'Endereco')),pessoas,normalizar(v(x,'UnidadeApoio') or ''),v(x,'OrdemServico'),x['horaApoio'],v(x,'MBA'),v(x,'MP'),v(x,'NumeroMBA'),v(x,'NumeroMP'),v(x,'Link_Endereco_Alvo'))
    grupos[chave].append(x)
consolidados=[]
for grupo in grupos.values():
    if len(grupo)<2:continue
    principal=grupo[0]
    consolidados.append([x['referencia'] for x in grupo])
    for x in grupo[1:]:
        x['registroPrincipal']=principal['referencia'];x['situacaoConferencia']='VERSÃO CONSOLIDADA';x['aprovadoParaCarga']=False
pares=[]
ativos=[x for x in doc['documentos'] if x['registroPrincipal']==x['referencia'] and not x['excluidoMultiplosEnderecos']]
for i,a in enumerate(ativos):
    for b in ativos[i+1:]:
        if not a['dataConteudo'] or not b['dataConteudo']:continue
        mesmo_end=bool(norm_end(v(a,'Endereco'))) and norm_end(v(a,'Endereco'))==norm_end(v(b,'Endereco'))
        nomes_a={normalizar(x['Nome']) for x in a['alvos'] if x['Nome']!='DESCONHECIDO'};nomes_b={normalizar(x['Nome']) for x in b['alvos'] if x['Nome']!='DESCONHECIDO'}
        if mesmo_end or nomes_a & nomes_b:
            pares.append({'registros':[a['referencia'],b['referencia']],'diasDiferentes':a['dataConteudo']!=b['dataConteudo'],'mesmoEndereco':mesmo_end,'alvosEmComum':bool(nomes_a & nomes_b),'decisao':'Manter separados: dias diferentes.' if a['dataConteudo']!=b['dataConteudo'] else 'Manter separados: dados não integralmente equivalentes; conferir.'})
resumo=dict(Counter(x['situacaoConferencia'] for x in doc['documentos']))
doc['revisaoRegras']='2026-12-05';doc['resumoRevisao']=resumo;doc['gruposConsolidados']=consolidados;doc['comparacoes']=pares
doc['regraAlvos']='Cada pessoa permanece como item separado de alvos; futura carga cria/reutiliza Alvo por identidade verificada e vincula cada pessoa por PlanejamentoAlvo. Nunca fundir duas pessoas em um único registro.'
(ROOT/'etapa2-revisada.json').write_text(json.dumps(doc,ensure_ascii=False,indent=2),encoding='utf-8')
lines=['PLANEJAMENTOS SIMPLIFICADOS — REVISÃO DE 05/12/2026',json.dumps(resumo,ensure_ascii=False),
       'Base: 82 registros-fonte. Versões consolidadas não representam novos planejamentos.',
       'Data: somente preliminares. Horário ausente/duvidoso: primeiro horário do Quadro de Horários; se não houver, 05:00. OS ausente: 000. Nº MBA/MP ausente: em branco.',
       'Sem nome de alvo: item provisório DESCONHECIDO exclusivo do planejamento, nunca vinculado a outra pessoa apenas pelo nome.',
       'API precisa fornecer apenas latitude e longitude. Endereço usado é o texto do planejamento; endereço da API é somente evidência complementar.',
       'Links de coordenadas e drop-off: fora das etapas automáticas, sem geocodificação reversa.',doc['regraAlvos'],
       'Nenhuma migration criada/executada; nenhum dado alterado no banco.','', 'CONSOLIDAÇÕES CONFIRMADAS:']
lines+=[' / '.join(g) for g in consolidados]
lines+=['','COMPARAÇÕES MANTIDAS SEPARADAS:']+[str(p) for p in pares]
for x in doc['documentos']:
    lines+=['','='*85,x['referencia']+' — '+x['nomeArquivo'],'Situação: '+x['situacaoConferencia'],'Registro principal: '+x['registroPrincipal'],'Data das preliminares: '+str(x['dataConteudo'] or 'PENDENTE'),'Horário: '+x['horaApoio']+(' (padrão autorizado)' if x['horarioPadronizado'] else '')]
    for k in ['OrdemServico','UnidadeApoio','MBA','MP','NumeroMBA','NumeroMP','Endereco','Link_Endereco_Alvo']:lines.append(k+': '+('' if v(x,k) is None else str(v(x,k))))
    lines+=['ALVOS — '+str(len(x['alvos']))+' registros separados:']
    for a in x['alvos']:
        lines.append('Alvo '+str(a['indiceNoPlanejamento']))
        for k in ['Nome','Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento']:lines.append('  '+k+': '+str(a.get(k) or ''))
        lines+=['  Origem: '+a['status'],*['  Nota: '+s for s in a['pendencias']]]
    lines+=['Referência API: '+str(x.get('Referencia') or ''),'Latitude API: '+str(x.get('Latitude') if x.get('Latitude') is not None else ''),'Longitude API: '+str(x.get('Longitude') if x.get('Longitude') is not None else ''),'Pendências atuais:',*['- '+s for s in x['pendencias']],'Regras aplicadas:',*x['regrasAplicadas'],'Preliminares — evidência:',*x.get('textoPreliminares',[]),'Identificação — evidência:',*x['textoIdentificacao'],'OCR — não conferido:',*x['textoOCRNaoConferido'],'Fontes:',*[f['url'] for f in x['fontes']]]
text='\n'.join(lines)+'\n'
(ROOT/'Planejamentos-Simplificados-Conferencia.txt').write_text(text,encoding='utf-8-sig')
(ROOT/'Planejamentos-Simplificados-Conferencia.html').write_text('<!doctype html><html lang="pt-BR"><meta charset="utf-8"><title>ETL revisada</title><style>body{max-width:1100px;margin:40px auto;padding:20px;font:16px/1.5 system-ui}pre{white-space:pre-wrap;overflow-wrap:anywhere;font:inherit}</style><h1>Conferência — regras revisadas</h1><pre>'+html.escape(text)+'</pre></html>',encoding='utf-8')
manual=['PLANEJAMENTOS PARA PREENCHIMENTO MANUAL — FORA DAS ETAPAS AUTOMÁTICAS']
for x in doc['documentos']:
    if x['foraEtapasAutomaticas'] and not x['excluidoMultiplosEnderecos']:
        manual += ['',x['referencia']+' — '+x['nomeArquivo'],'Data das preliminares: '+str(x['dataConteudo'] or 'não identificada'),'Motivo: '+('link aponta para coordenadas' if x['linkApontaCoordenadas'] else 'Alvo / Drop Off'),str(v(x,'Link_Endereco_Alvo')),*[f['url'] for f in x['fontes']]]
(ROOT/'Preenchimento-Manual.txt').write_text('\n'.join(manual),encoding='utf-8-sig')
auditoria=['CONFERÊNCIA DOS LINKS DO ALVO — 05/12/2026',
           'Releitura de Resumo das Localizações nos documentos originais. Links de rotas, PRPO, desembarque e ZPH não substituem ALVO.',
           'Destino histórico é usado somente para classificar o link. Coordenadas da URL não foram importadas.']
for x in doc['documentos']:
    auditoria+=['',x['referencia']+' — '+x['nomeArquivo'],
                'Link selecionado: '+str(v(x,'Link_Endereco_Alvo') or 'Não identificado sob ALVO/CASA ALVO'),
                'Evidência literal: '+str(x['campos']['Link_Endereco_Alvo'].get('evidencias',[])),
                'Destino registrado: '+x['evidenciaTipoLink']['urlDestino'],
                'Retorno API: '+str(x['consultaMaps']),
                'Horário: '+x['horaApoio'],
                'Evidência do quadro: '+x.get('evidenciaHorario','Horário já identificado nas informações preliminares.')]
(ROOT/'Conferencia-Links-Alvo.txt').write_text('\n'.join(auditoria)+'\n',encoding='utf-8-sig')
print(json.dumps({'situacoes':resumo,'consolidados':consolidados,'manual':sum(x['foraEtapasAutomaticas'] and not x['excluidoMultiplosEnderecos'] for x in doc['documentos']),'faltamAlvos':sum(not x['alvos'] and not x['excluidoMultiplosEnderecos'] for x in doc['documentos']),'diasDiferentes':sum(p['diasDiferentes'] for p in pares)},ensure_ascii=False))
