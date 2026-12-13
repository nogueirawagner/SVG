"""Confirmações explícitas do usuário em 13/12/2026; não altera originais."""
EXCLUIDOS = {'SOEII-069'}
FORA_CARGA = {'SOEII-056','SOEII-057'}
CORRECOES = {
 1: dict(Endereco='Quadra 61, Rua 50, Lote 22, ESTRUTURAL/DF',Link_Endereco_Alvo='https://maps.app.goo.gl/f3pAKs2Jx1jndP3j6'),
 4: dict(Endereco='Invasão Próxima à Unidade de Internação.',Link_Endereco_Alvo='https://maps.app.goo.gl/T7K7yWAHxp4cD17K7'),
 11: dict(Endereco='SHA CONJUNTO 05 CHÁCARA 140 B (PENÚLTIMA CASA) – ARNIQUEIRAS/DF',Link_Endereco_Alvo='https://maps.app.goo.gl/hf9TPoEkX2dGrotQ8',MBA=True,MP=True),
 15: dict(Endereco='COLÔNIA AGRÍCOLA RIACHO FUNDO I, CHÁCARA 23, LOTE 21, RIACHO FUNDO',Link_Endereco_Alvo='https://maps.app.goo.gl/7ecccBt6KWUHqt6M7'),
 16: dict(Endereco='Banca PH IMPORTS – Feira dos Importados – A-238/A-240; Banca PH IMPORTS – Feira dos Importados – A-26',Link_Endereco_Alvo='https://maps.app.goo.gl/2cUnNSzAhBhUM2mUA'),
 23: dict(Endereco='QUADRA 4, CONJUNTO 8, CASA 14, SETOR NORTE, ESTRUTURAL/DF',Link_Endereco_Alvo='https://maps.app.goo.gl/oDYQMR6DwbaNumEU6'),
 24: dict(Endereco='QUADRA 401, CONJUNTO B, CASA 26, POR DO SOL – CEILÂNDIA',Link_Endereco_Alvo='https://maps.app.goo.gl/UumwR9SMvKUkA89h7'),
 25: dict(Endereco='SHSN - CHACARA 06 CONJUNTO B LOTE 13',Link_Endereco_Alvo='https://maps.app.goo.gl/S7dHBedsgpCtgU1V6'),
 26: dict(Endereco='SHSN, Chácara 26, Lote 09, Sol Nascente- DF',Referencia='SHSN, Chácara 150, Quadra 01, Conjunto Q, Sol Nascente – DF',Link_Endereco_Alvo='https://maps.app.goo.gl/ZWpGoD9sjJ38tFMYA'),
 38: dict(Endereco='Chácara Ctarque, Rua do Bakuk, Santa Maria/DF',Link_Endereco_Alvo='https://maps.app.goo.gl/S6x5ekDUpdehKkaYA',Latitude=-16.03943190901358,Longitude=-47.986920459003606),
 42: dict(Endereco='Qd 10 Conj. C Cs 34 – Varjão/DF',Link_Endereco_Alvo='https://maps.app.goo.gl/z6x8FHerNvGaMqLX8',Latitude=-15.707785861218634,Longitude=-47.881585208698205),
 44: dict(Endereco='QR 829/833 CONJUNTO 5 CASA 34 – SAMAMBAIA',Link_Endereco_Alvo='https://maps.app.goo.gl/QCdLvoGVkGgEm6796',Latitude=-15.88766,Longitude=-48.14452)
}
ALVOS={
11:[dict(Nome='HELBERT DA COSTA ALVES',RG='3502562 SSP/DF',NomeMae='Maria Aparecida Vitorino da Costa')],
23:[dict(Nome='JEREMIAS BARBOSA DA SILVA',Alcunha='JEREBA',NomePai='PAULO DA SILVA',NomeMae='SARA ALVES BARBOSA',Naturalidade='Corrente /PI',DataNascimento='2003-03-05',Sexo='Masculino',RG='4364530 SSP/DF')],
24:[dict(Nome='EDILSON CORDEIRO RODRIGUES',NomePai='LORIVAL CORDEIRO DE OLIVEIRA',NomeMae='CIRENE DE OLIVEIRA RODRIGUES',Nacionalidade='BRASILEIRA',Naturalidade='BRASÍLIA / DF',DataNascimento='1962-01-06',Sexo='Masculino',RG='557517 SSP/DF')],
25:[dict(Nome='RAQUEL PEREIRA DA SILVA',NomeMae='Debora Pereira da SILVA',RG='3017649',CPF='04709386170',DataNascimento='1993-07-29'),dict(Nome='Johne De sousa Lima',NomeMae='Maria Lima da Rocha de sousa',NomePai='Joao de Sousa Lima',DataNascimento='1997-02-10',RG='3237551',CPF='05265972161')],
44:[dict(Nome='THYAGO HENRIQUE SOARES CAVALCANTE',FiliacaoTexto='MARIA IZABEL SOARES CAVALCANTE e GILBERTO SOARES CAVALCANTE',DataNascimento='1988-12-20',CPF='039.097.833-76',RG='4.213.365 SSP/DF')]
}

def aplicar(records):
    import copy
    for r in records:
        n=int(r['referencia'].split('-')[-1])
        if n not in CORRECOES:continue
        r['confirmacaoUsuario']={'data':'2026-12-13','origem':'Correções explícitas no chat','campos':CORRECOES[n],'alvos':ALVOS.get(n)}
        r['proposta'].update(CORRECOES[n])
        r['proposta'].setdefault('Referencia',r['proposta']['Endereco'])
        if n in ALVOS:
            updated=[]
            for a in ALVOS[n]:
                old=next((v for v in r['alvos'] if v['Nome'].upper()==a['Nome'].upper()),{})
                merged={**dict.fromkeys(['Nome','Alcunha','NomeMae','NomePai','CPF','RG','DataNascimento','FiliacaoTexto']),**copy.deepcopy(old),**a}
                updated.append(merged)
            r['alvos']=updated
        # Resolve only address/link issues covered by this confirmation.
        r['pendencias']=[p for p in r['pendencias'] if not p.startswith(('Link ALVO','Mais de um link ALVO','Endereço textual'))]
        if n in (1,11):
            r['foraCargaMultiendereco']=False
            r['pendencias']=[p for p in r['pendencias'] if not p.startswith('Múltiplos endereços')]
        if n in (16,26):
            r['observacoes'].append('Link confirmado pelo usuário. Mantida a exclusão da carga automática mencionada na conferência; coordenadas podem ser preenchidas sem liberar a carga.')
        r['observacoes'].append('Endereço/link confirmado pelo usuário em 13/12/2026, prevalecendo sobre o rótulo do documento original.')
        r['status']='FORA DA CARGA — MÚLTIPLOS ENDEREÇOS' if r['foraCargaMultiendereco'] else 'PENDENTE DE CONFERÊNCIA' if r['pendencias'] else 'EXTRAÍDO — AGUARDA GEOLOCALIZAÇÃO'
    # Explicit prior confirmations recorded in the user's workbook take precedence.
    for r in records:
        n=int(r['referencia'].split('-')[-1])
        if n in (42,59):
            p=r['proposta'];p['DataPrevista']=r['planilha']['DataPrevista'][:10]+p['DataPrevista'][10:]
            p['OrigemData']='Correção confirmada na aba ControleETL da planilha do usuário'
            if n==59:p['OrdemServico']=r['planilha']['OrdemServico']
            r['pendencias']=[v for v in r['pendencias'] if not v.startswith(('Data divergente','OS divergente'))]
    for r in records:
        if r['referencia'] in ('SOEII-016','SOEII-026'):
            r['foraCargaMultiendereco']=False
            r['pendencias']=[p for p in r['pendencias'] if not p.startswith('Múltiplos endereços')]
            r['observacoes']=[p for p in r['observacoes'] if not p.startswith('Link confirmado pelo usuário. Mantida')]
            r['observacoes'].append('Inclusão na carga autorizada expressamente em 13/12/2026, usando endereço e link confirmados.')
        if r['referencia'] in FORA_CARGA:
            r['foraCargaPorDecisaoUsuario']=True
            r['observacoes'].append('Usuário determinou em 13/12/2026 deixar fora da carga; não criar alvo desconhecido.')
