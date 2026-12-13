"""Consolidação restrita à seleção do usuário. Não altera a planilha nem o banco."""
import json, re, hashlib, sys
from pathlib import Path
from datetime import datetime
import openpyxl

ORIGEM=Path(r'C:\Users\engno\Downloads\ETL_Planejamentos_SOR.xlsx')
OUT=Path('artifacts/etl-selecao-sor-20261206')
OUT.mkdir(parents=True,exist_ok=True)

def preparar():
    w=openpyxl.load_workbook(ORIGEM,data_only=True)
    fontes=json.loads(Path('artifacts/etl-planejamentos/documentos-unicos.json').read_text(encoding='utf-8'))
    por_id={f['id']:d for d in fontes for f in d['fontesIdenticas']}
    linhas=[]
    for s in w:
        cab=[c.value for c in s[1]]
        if len(cab)<9 or cab[8]!='LinkArquivoOrigem':continue
        for cells in list(s.rows)[1:]:
            if not any(c.value is not None for c in cells):continue
            dados=dict(zip(cab,[c.value.isoformat() if isinstance(c.value,datetime) else c.value for c in cells]))
            link=cells[8].hyperlink.target if cells[8].hyperlink else cells[8].value
            match=re.search(r'/d/([\w-]+)',link or '')
            fid=match[1] if match else None
            d=por_id.get(fid)
            linhas.append({'aba':s.title,'linha':cells[0].row,'planilha':dados,'link':link,'fileId':fid,'referencia':d['referencia'] if d else None})
    resultado={'planilha':str(ORIGEM),'sha256Planilha':hashlib.sha256(ORIGEM.read_bytes()).hexdigest(),'selecionados':linhas}
    (OUT/'selecao.json').write_text(json.dumps(resultado,ensure_ascii=False,indent=2),encoding='utf-8')
    print(json.dumps({'linhas':len(linhas),'idsUnicos':len(set(x['fileId'] for x in linhas)),'localizadosCache':sum(x['referencia'] is not None for x in linhas),'selecao':linhas},ensure_ascii=False))

def evidencias(inicio=0,fim=36):
    from etapa1 import sections
    docs={d['referencia']:d for d in json.loads(Path('artifacts/etl-planejamentos/documentos-unicos.json').read_text(encoding='utf-8'))}
    antigos={d['referencia']:d for d in json.loads(Path('artifacts/etl-planejamentos/essenciais-extraidos.json').read_text(encoding='utf-8'))['documentos']}
    selecao=json.loads((OUT/'selecao.json').read_text(encoding='utf-8'))['selecionados']
    for x in selecao[inicio:fim]:
        ref=x['referencia'];d=docs[ref];s,_=sections(d)
        print('\n###',ref,'LINHA',x['linha'],x['planilha']['Titulo'])
        for grupo in ['preliminares','alvos','endereco','localizacoes']:
            print(grupo.upper(), '\n'.join(e['texto'] for e in s.get(grupo,[])))
        print('OCR', '\n'.join(e['texto'] for e in antigos.get(ref,{}).get('identificacaoOCR',[])))

def renderizar(refs):
    import pypdfium2 as pdfium
    from etapa1 import sections
    raiz=Path('artifacts/etl-planejamentos')
    docs={d['referencia']:d for d in json.loads((raiz/'documentos-unicos.json').read_text(encoding='utf-8'))}
    destino=Path('tmp/pdfs/etl-selecao');destino.mkdir(parents=True,exist_ok=True)
    for ref in refs:
        d=docs[ref];s,_=sections(d)
        paginas=sorted(set(e['pagina'] for e in s.get('alvos',[]) if e.get('pagina')))
        arquivo=pdfium.PdfDocument(str(raiz/d['original']))
        for numero in paginas[:2]:
            png=destino/f'{ref}-p{numero}.png'
            arquivo[numero-1].render(scale=1.7).to_pil().save(png)
            print(str(png.resolve()))

def consolidar():
    from etapa1 import sections, campos, alvos_extraidos, NOMES, cpf_valido, data_iso
    raiz=Path('artifacts/etl-planejamentos')
    selecao=json.loads((OUT/'selecao.json').read_text(encoding='utf-8'))
    docs={d['referencia']:d for d in json.loads((raiz/'documentos-unicos.json').read_text(encoding='utf-8'))}
    meta={m['id']:m for m in json.loads((OUT/'metadata-drive.json').read_text(encoding='utf-8'))}
    # Transcrições de rótulos textuais conferidos nas páginas dos próprios arquivos selecionados.
    # Não identifica pessoas por retratos nem usa dados de documentos fora da seleção.
    revisados={
      'D004':[dict(Nome='PEDRO HENRIQUE DA SILVA SALES',Alcunha='CABRON',NomeMae='Cleonice da Silva Sales',NomePai='Deusvan Sales da Costa',RG='2302011 SSP/DF',CPF='000.957.251-13',DataNascimento='18/01/1985')],
      'D006':[dict(Nome='DESCONHECIDO')],
      'D017':[dict(Nome='THIAGO DA SILVA RODRIGUES',RG='2378570 SSP/DF',CPF='004.412.881-97',DataNascimento='01/11/1984',FiliacaoTexto='PEDRO JAIME RODRIGUES DE ALMEIDA; ANA LUIZA CONCEICAO DA SILVA')],
      'D022':[dict(Nome='MAYKSSON MILLER CANTANHÊDE SILVA',NomeMae='Antonia Maria Cantanhêde Reis',NomePai='Marcos Antônio da Silva',DataNascimento='31/08/1993',RG='3028337')],
      'D026':[dict(Nome='WANDERSON FERNANDO DA COSTA',NomeMae='Marlene Maria da Costa',DataNascimento='31/05/1995')],
      'D028':[dict(Nome='LUCAS FELIPE PEREIRA',CPF='073.669.681-45',RG='3741741 SSP/DF',DataNascimento='05/11/1997',FiliacaoTexto='Lucilene Laiane Amarante Silva e Cleilton Alberto Pereira')],
      'D030':[dict(Nome='FELIPE GUSTAVO CARDOSO DA CONCEIÇÃO',CPF='101.628.351-24',DataNascimento='03/06/2008',FiliacaoTexto='Luzenir Cardoso de Carvalho'),dict(Nome='ALEXANDRE CARDOSO DA CONCEIÇÃO',CPF='714.140.891-63',DataNascimento='03/11/2001',FiliacaoTexto='Luzenir Cardoso de Carvalho')],
      'D036':[dict(Nome='Maicon William de Oliveira Araújo',RG='2.630.971 DF',CPF='018.618.431-00',DataNascimento='25/10/1985',NomeMae='Gracilene de Oliveira De Araújo',NomePai='Gelson Galdino de Araújo')],
      'D042':[dict(Nome=n) for n in ['Ronaldo de Oliveira','Pedro Henrique Viegas de Oliveira','Paulo Vitor Viegas de Oliveira']],
      'D044':[dict(Nome=n) for n in ['DANIEL PEREIRA DA SILVA','ROBERT CAUAN CORTES PEREIRA']],
      'D047':[dict(Nome='Jonilson Santana de Oliveira',RG='2.373.040 DF',CPF='170.163.118-05',DataNascimento='20/09/1973',NomeMae='Neliene Santana de Oliveira',NomePai='João Cirilo de Oliveira')],
      'D051':[dict(Nome='MATHEUS CARVALHO SANDES',DataNascimento='09/02/1997',RG='3500732 SSP/DF')],
      'D053':[dict(Nome='PHILIPE MOREIRA DE FREITAS',Alcunha='FALCÃO',DataNascimento='08/08/1992',RG='2.918.217 SSP/DF',CPF='039.839.971-98'),dict(Nome='KAUE RODRIGUES BORGES',Alcunha='BEIÇO',DataNascimento='20/11/2007',RG='4.345.800 SSP/DF')],
      'D054':[dict(Nome='ELIAS JOSÉ GONCALVES',Alcunha='DENTÃO',NomeMae='NAIR LUIZ GONÇALVES',NomePai='AECIO JOSE GONÇALVES',RG='3344864 SSP/DF',CPF='062.620.021-03',DataNascimento='03/11/1993')],
      'D057':[dict(Nome='RUBEM LINO RAMOS',NomeMae='Creunice Lino da Silva',NomePai='Augusto Saldanha Ramos Neto',CPF='05459584159',DataNascimento='28/02/1996')],
      'D063':[dict(Nome='ANDRE CHRISTIAN ALVES DA SILVA',RG='3728371 SSP/DF',CPF='073.050.911-70',DataNascimento='07/04/2001',FiliacaoTexto='Carla Alves da Silva e José Damião da Silva')],
      'D064':[dict(Nome='WILLIAM SILVA MIRANDA',Alcunha='CHUCHU')],
      'D080':[dict(Nome='NAYARA PEREIRA NETO',CPF='081.000.581-64'),dict(Nome='RODRIGO ALVES LIMA',Alcunha='PIVETE',DataNascimento='05/04/2002',CPF='044.234.861-48')],
      'D085':[dict(Nome='Charles Wilker da Silva Moreira')],
      'D087':[dict(Nome='ARLAN COTRIM DOS SANTOS',RG='4.272.793 DF',CPF='908.999.705-91',DataNascimento='28/02/1976')],
      'D090':[dict(Nome='ELIELSON ALVES DA SILVA',CPF='703.042.461-15',RG='1669006 SSP/DF',DataNascimento='17/03/1980',FiliacaoTexto='Maria Do Socorro Silva e Manoel Luiz da Silva')],
      'D092':[dict(Nome='Ana Carolina de Jesus Silva',RG='3.606.659 DF',NomeMae='Pedrolina de Jesus Soares',NomePai='José Augustinho da Silva',CPF='087.380.751-05',DataNascimento='19/02/2000')],
      'D094':[dict(Nome='DESCONHECIDO',NomePai='MAURO CESAR SCAPIM',NomeMae='MONICA VALERIA ARAUJO OLIVEIRA SCAPIM',DataNascimento='28/11/1993',RG='2750188 SSP/DF')]
    }
    enderecos={'D011':'QNN 18, Conjunto B, Casa 41, Ceilândia/DF','D034':None,'D057':'QR 1033, Conjunto 01, Casa 23, Samambaia/DF','D063':'QR 211, conjunto 4, lote 07, Samambaia Norte/DF','D080':'QR 303, Conjunto F, Lote 6, Santa Maria/DF','D083':'Qd. 57, Lt. 03, Jardim Palmeiras, Planaltina/GO'}
    alertas={
      'D014':['Unidade divergente: planilha CORPATRI; informações preliminares 32ª DP.'],
      'D006':['Nome não informado: DESCONHECIDO. As duas fotografias não permitem determinar a quantidade de pessoas distintas.'],
      'D080':['Link ALVO do resumo contém coordenadas explícitas: reservado para análise manual, sem geocodificação reversa. Há outro link ALVO no resumo de rotas, preservado no JSON para conferência.'],
      'D034':['Endereço textual não preenchido no original; não inferido das imagens de rota.'],
      'D044':['Unidade divergente: planilha P18; introdução CORD. Introdução menciona MBA, mas identificação contém PREVENTIVA.'],
      'D048':['OS 182/2026 e data de apoio 15/10/2025 constam no documento: conferir o ano da OS.','Link rotulado Alvo / Drop Off; confirmar se corresponde ao imóvel.'],
      'D053':['Múltiplos endereços: manter separado da carga até conferência manual.'],
      'D083':['Introdução prevê mais de um endereço; seção ALVO SOR individualiza um. Confirmar o recorte antes da carga.'],
      'D085':['Link do endereço difere do link ALVO no resumo. Preservado o do resumo; confirmar.','Dados adicionais cortados na imagem: não completados.'],
      'D087':['Filiação cortada no original: nomes completos de pai e mãe não transcritos.'],
      'D090':['Resumo informa CONDOMÍNIO, não ALVO: link excluído da seleção para geolocalização.'],
      'D092':['Data divergente: planilha 05/10/2023; conteúdo preliminar 05/11/2023. Proposta segue o conteúdo.'],
      'D094':['Nome ausente na identificação: DESCONHECIDO; dados textuais de filiação e RG preservados.']
    }
    registros=[]
    for sel in selecao['selecionados']:
        ref=sel['referencia'];d=docs[ref];s,_=sections(d);f=campos(d,s);p=sel['planilha']
        binary=raiz/d['original'];assert hashlib.md5(binary.read_bytes()).hexdigest()==meta[sel['fileId']]['md5_checksum']
        alvos=alvos_extraidos(ref,[l['texto'] for l in s.get('alvos',[])],[])
        if ref in revisados:
            alvos=[{**dict.fromkeys(['Nome','Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento','FiliacaoTexto']),**a,'status':'texto_conferido_no_original'} for a in revisados[ref]]
        assert alvos,ref
        avisos=list(alertas.get(ref,[]))
        for a in alvos:
            a['pendencias']=[]
            if a.get('CPF') and not cpf_valido(a['CPF']):
                a['pendencias'].append('CPF com dígitos verificadores inválidos no original; não corrigido.')
                avisos.append('CPF a conferir: '+a['Nome'])
            if a.get('FiliacaoTexto'):a['pendencias'].append('Filiação preservada como escrita; papéis de pai/mãe não inferidos sem rótulos explícitos.')
        if ref in enderecos:f['Endereco']={**f['Endereco'],'valor':enderecos[ref],'status':'conferido_no_original'}
        # Apenas localizações explicitamente identificadas como ALVO; não usar rotas ou pontos de apoio.
        from etapa1 import one
        locais_alvo=[l for l in s.get('localizacoes',[]) if re.match(r'^[\s•*\-]*(?:CASA\s+|LOCALIZA[CÇ][AÃ]O\s+(?:DO\s+)?)?ALVO(?:\s*(?:\d+|ALFA|BRAVO|\([^)]*\)))?\s*[:–-]',l['texto'],re.I)]
        candidatos=[]
        for l in locais_alvo:
            urls=re.findall(r'https?://[^\s<>"|]+',l['texto'])
            if d['tipo']!='application/pdf':urls += [x['url'] for x in d['links'] if x.get('bloco')==l['bloco']]
            candidatos.extend((url.rstrip('.,;)'),l) for url in set(urls))
        f['Link_Endereco_Alvo']=one(candidatos)
        s['localizacoes']=locais_alvo
        # Primeiro horário da introdução; na ausência, primeiro do quadro de horários.
        pre='\n'.join(l['texto'] for l in s.get('preliminares',[]))
        full='\n'.join(b['texto'] for b in d['blocos'])
        ht=r'\b([01]?\d|2[0-3])\s*(?::\s*([0-5]\d)|h(?:\s*([0-5]\d))?)(?:min|m)?(?!\w)'
        hm=re.search(ht,pre,re.I);origemhora='informações preliminares'
        if not hm:
            quadro=re.split(r'QUADRO\s+(?:DE\s+)?HOR[ÁA]RIOS?',full,flags=re.I)
            # O último cabeçalho evita confundir o sumário com o quadro efetivo.
            hm=re.search(ht,quadro[-1],re.I) if len(quadro)>1 else None
            origemhora='primeiro horário do quadro' if hm else 'padrão solicitado: 05:00'
        hora=f'{int(hm[1]):02}:{hm[2] or hm[3] or "00"}' if hm else '05:00'
        data=data_iso(f['DataOperacao']['valor'] or '') or p['DataPrevista'][:10]
        proposta={k:p.get(k) for k in ['UnidadeApoio','OrdemServico','MBA','MP','Secao','Matricula']}
        proposta.update(DataPrevista=data+'T'+hora+':00',OrigemHorario=origemhora,OrigemData='conteúdo preliminar' if f['DataOperacao']['valor'] else 'planilha fornecida',NumeroMBA=f['NumeroMBA']['valor'],NumeroMP=None,Endereco=f['Endereco']['valor'],Link_Endereco_Alvo=f['Link_Endereco_Alvo']['valor'],Latitude=None,Longitude=None)
        if ref=='D080':proposta['NumeroMP']='0765191-05.2025.8.07.0001.01.0002-26'
        if proposta['Endereco']:proposta['Endereco']=re.sub(r'^[\s•➔→*-]+','',proposta['Endereco'])
        for flag in ['MBA','MP']:
            if proposta[flag] is None:proposta[flag]=f[flag]['valor']
            elif proposta[flag] in [0,1]:proposta[flag]=bool(proposta[flag])
        confirmacao=None
        if ref in ['D048','D090']:
            correcoes={'Link_Endereco_Alvo':{'D048':'https://maps.app.goo.gl/XifU5d7ksiHCfxrQ8','D090':'https://goo.gl/maps/2RQtuS4aX3CY5NjV9'}[ref]}
            if ref=='D048':correcoes.update(OrdemServico='182/2025',DataPrevista='2025-10-15T'+hora+':00',OrigemData='confirmada pelo usuário')
            proposta.update(correcoes)
            confirmacao={'data':'2026-12-08','origem':'Confirmação explícita do usuário no chat','campos':correcoes}
            avisos=[]  # As divergências deste registro foram resolvidas pela confirmação acima.
        ajustes_manualmente_confirmados={
            'D014':{'UnidadeApoio':'CORPATRI'},
            'D006':{},
            'D087':{},
            'D085':{'Link_Endereco_Alvo':'https://goo.gl/maps/pA2g5cbiHEpuXWge9'},
            'D080':{'Link_Endereco_Alvo':'https://maps.app.goo.gl/U2eM3evLgPqs3sGE9','Latitude':-16.03655963551021,'Longitude':-48.029382202456986},
            'D044':{'UnidadeApoio':'P18','MBA':True},
            'D083':{'Endereco':'Qd. 57, Lt. 03, Jardim Palmeiras, Planaltina/GO','Link_Endereco_Alvo':'https://goo.gl/maps/btRbCNtBgrT2Jmff6'},
            'D034':{'Endereco':'Rua 67 Qd. 154 Lote 3, Parque Estrela Dalva, Santo Antonio do Descoberto, Goiás.','Link_Endereco_Alvo':'https://goo.gl/maps/evQq1oHwP5kFSjDB8?coh=178572&entry=tt'},
            'D094':{},
            'D092':{'DataPrevista':'2023-10-05T'+hora+':00','OrigemData':'confirmada pelo usuário'},
            'D053':{'Endereco':'Fundos das Chácaras','Link_Endereco_Alvo':'https://maps.app.goo.gl/2ryMfXbc9TJmLZDs9'}
        }
        ajustes_alvos={
            'D006':{'Nome':'DESCONHECIDO'},
            'D087':{'Nome':'Arlan Cotrim dos Santos','NomePai':'Sidney Mascarenhas dos Santos','NomeMae':'Vera Alice Cotrim dos Santos'},
            'D083':{'Nome':'Eliel Couto Franco'},
            'D094':{'Nome':'Desconhecido','NomePai':'Mauro Cesar Scapim','NomeMae':'Monica Valeria Araujo Oliviera Scapim','DataNascimento':'28/11/1993','RG':'2750188 SSPDF'}
        }
        if ref in ajustes_manualmente_confirmados:
            correcoes=ajustes_manualmente_confirmados[ref]
            proposta.update(correcoes)
            confirmacao={'data':'2026-12-08','origem':'Conferência manual explícita do usuário no chat','campos':correcoes}
            if ref in ajustes_alvos:
                assert len(alvos)==1,ref
                alvos[0].update(ajustes_alvos[ref])
                alvos[0]['status']='confirmado_pelo_usuario'
                confirmacao['alvo']=ajustes_alvos[ref]
            if ref=='D006':confirmacao['quantidadeAlvos']=1
            # Preserva avisos que a correção não resolve: dados adicionais cortados não foram fornecidos.
            avisos=['Dados adicionais cortados na imagem: não completados.'] if ref=='D085' else []
        if not proposta['Link_Endereco_Alvo']:avisos.append('Sem link ALVO inequívoco no Resumo das Localizações; conferência manual necessária.')
        registros.append({**sel,'arquivo':d['nome'],'sha256Original':hashlib.sha256(binary.read_bytes()).hexdigest(),'identicoAoDrive':True,'proposta':proposta,'camposDocumento':f,'alvos':alvos,'avisosConferencia':avisos,'aprovadoParaCarga':False,'geolocalizacao':'Não consultada nesta etapa','linksOriginais':d['links'],'evidencias':{g:s.get(g,[]) for g in ['preliminares','alvos','endereco','localizacoes']}})
        if confirmacao:registros[-1]['confirmacaoUsuario']=confirmacao
        if ref=='D080':registros[-1]['geolocalizacao']='Coordenadas informadas e confirmadas pelo usuário em 08/12/2026; sem consulta à API.'
    arquivo_api=OUT/'coordenadas-api.json'
    if arquivo_api.exists():
        consultas={x['referencia']:x for x in json.loads(arquivo_api.read_text(encoding='utf-8'))}
        for r in registros:
            consulta=consultas.get(r['referencia'])
            if not consulta or consulta['link']!=r['proposta']['Link_Endereco_Alvo']:continue
            r['consultaMaps']=consulta
            if r['proposta']['Latitude'] is not None:continue
            if consulta['status']=='retorno_api':
                retorno=consulta['resultado']
                r['proposta'].update(Latitude=retorno['Latitude'],Longitude=retorno['Longitude'])
                r['geolocalizacao']='Retorno da Places API; conferir correspondência com o endereço do planejamento.'
            else:r['geolocalizacao']='Pendente: '+consulta['motivo']
    arquivo_pontos=OUT/'coordenadas-pontos.json'
    if arquivo_pontos.exists():
        pontos={x['referencia']:x for x in json.loads(arquivo_pontos.read_text(encoding='utf-8'))}
        for r in registros:
            ponto=pontos.get(r['referencia'])
            if not ponto or ponto['link']!=r['proposta']['Link_Endereco_Alvo']:continue
            r['extracaoPonto']=ponto
            if ponto['status']=='coordenadas_do_ponto' and r['proposta']['Latitude'] is None:
                r['proposta'].update(ponto['resultado'])
                r['geolocalizacao']='Coordenadas extraídas do ponto explícito do link, conforme autorização do usuário; sem geocodificação reversa. Centro da câmera não utilizado.'
    resultado={'geradoEm':'2026-12-08','origemPlanilha':selecao['planilha'],'sha256Planilha':selecao['sha256Planilha'],'totalPlanejamentos':len(registros),'totalRegistrosAlvos':sum(len(r['alvos']) for r in registros),'registros':registros}
    (OUT/'consolidacao.json').write_text(json.dumps(resultado,ensure_ascii=False,indent=2),encoding='utf-8')
    def show(v):return 'Não informado' if v is None else ('Sim' if v is True else 'Não' if v is False else str(v))
    linhas=['CONSOLIDAÇÃO DOS PLANEJAMENTOS SOR — SELEÇÃO DO EXCEL','Atualização: 08/12/2026',f'Planejamentos: {len(registros)} | Registros de alvos: {resultado["totalRegistrosAlvos"]}',
      'Escopo: somente os 36 links da coluna I. Todos os originais foram comparados com o Drive por MD5 e são idênticos.',
      'Sem fotos, operadores ou viaturas. Sem carga no banco. D080 possui coordenadas fornecidas pelo usuário; extração dos pontos explícitos dos 25 links autorizada posteriormente, sem geocodificação reversa.',
      f'Com latitude e longitude: {sum(r["proposta"]["Latitude"] is not None and r["proposta"]["Longitude"] is not None for r in registros)} de {len(registros)}.',
      'Localizações: somente o item ALVO do Resumo das Localizações será usado para obter latitude e longitude. Condomínio, desembarque, PRPO, hospital, ZPH e rótulos mistos não substituem o ALVO.',
      'As confirmações manuais do usuário de 08/12/2026, registradas individualmente abaixo, prevalecem sobre a planilha e os documentos originais preservados, inclusive datas e links de localização.',
      'A planilha original permanece intacta. Valores dela são preservados abaixo, separadamente da extração.',
      'Campos ausentes não foram inventados. DESCONHECIDO é o marcador solicitado para nome ausente; não é uma identidade compartilhada.',
      'Filiação sem rótulo de pai/mãe foi mantida em texto. Data do conteúdo prevalece na proposta; horário segue introdução, quadro, ou 05:00.',
      'Nenhum registro está aprovado para carga nesta etapa. Os avisos abaixo são de conferência documental, não resultado da API.','', 'ÍNDICE DE CONFERÊNCIA']
    for r in registros:
        linhas.append(f'{r["referencia"]} | linha {r["linha"]} | {r["planilha"]["Titulo"]} | '+('; '.join(r['avisosConferencia']) or 'Sem divergência documental destacada'))
    for r in registros:
        linhas.extend(['','='*85,f'{r["referencia"]} — {r["arquivo"]}',f'Linha da planilha: {r["linha"]}',f'Origem: {r["link"]}','PLANILHA FORNECIDA'])
        linhas.extend(f'  {k}: {show(v)}' for k,v in r['planilha'].items() if k!='LinkArquivoOrigem')
        linhas.append('DADOS PROPOSTOS PARA CONFERÊNCIA')
        if r.get('confirmacaoUsuario'):
              linhas.append('CONFIRMAÇÃO DO USUÁRIO — 08/12/2026: '+json.dumps(r['confirmacaoUsuario'],ensure_ascii=False))
        linhas.extend(f'  {k}: {show(v)}' for k,v in r['proposta'].items())
        linhas.append('GEOLOCALIZAÇÃO: '+r['geolocalizacao'])
        for i,a in enumerate(r['alvos'],1):
            linhas.append(f'ALVO {i}')
            linhas.extend(f'  {k}: {show(a.get(k))}' for k in ['Nome','Alcunha','CPF','RG','DataNascimento','NomeMae','NomePai','FiliacaoTexto'])
            linhas.extend('  Nota: '+p for p in a.get('pendencias',[]))
        linhas.append('AVISOS: '+('; '.join(r['avisosConferencia']) or 'Sem divergência documental destacada.'))
        for g in ['preliminares','localizacoes']:
            linhas.append('EVIDÊNCIA — '+g.upper())
            linhas.extend(f'  [página {l.get("pagina") or "n/a"}, bloco {l["bloco"]}] {l["texto"]}' for l in r['evidencias'][g])
    (OUT/'Consolidacao_Planejamentos_SOR.txt').write_text('\n'.join(linhas)+'\n',encoding='utf-8-sig')
    assert len(registros)==36 and len({r['fileId'] for r in registros})==36
    assert hashlib.sha256(ORIGEM.read_bytes()).hexdigest()==selecao['sha256Planilha']
    print(json.dumps({'planejamentos':len(registros),'alvos':resultado['totalRegistrosAlvos'],'comAvisos':sum(bool(r['avisosConferencia']) for r in registros),'semLinkUnico':[r['referencia'] for r in registros if not r['proposta']['Link_Endereco_Alvo']]},ensure_ascii=False))

if __name__=='__main__':
    if len(sys.argv)>1 and sys.argv[1]=='evidencias':evidencias(int(sys.argv[2]),int(sys.argv[3]))
    elif len(sys.argv)>1 and sys.argv[1]=='render':renderizar(sys.argv[2:])
    elif len(sys.argv)>1 and sys.argv[1]=='consolidar':consolidar()
    else:preparar()
