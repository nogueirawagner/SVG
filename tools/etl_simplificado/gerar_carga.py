"""Gera carga EF6 revisável a partir do TXT conferido. Nunca conecta ao banco."""
import json,re,hashlib,shutil
from pathlib import Path
from datetime import datetime
from decimal import Decimal, ROUND_HALF_UP
from etapa1 import cpf_valido

ROOT=Path(__file__).resolve().parents[2]
SOURCE=ROOT/'artifacts/etl-selecao-sor-20261206/Consolidacao_Planejamentos_SOR.txt'
OUT=ROOT/'artifacts/etl-selecao-sor-20261206/carga'
NAME='202612111200'
MID=NAME+'000_'+NAME

def campos(text):
    result={};key=None
    for line in text.splitlines():
        m=re.match(r'^  (\w+): (.*)$',line)
        if m:
            key=m[1]
            if key in result:raise ValueError('Campo duplicado: '+key)
            result[key]=None if m[2]=='Não informado' else m[2]
        elif key and line.strip() and not re.match(r'^(CONFIRMAÇÃO|GEOLOCALIZAÇÃO|  Nota:)',line):
            result[key]=(result[key] or '')+'\n'+line.strip()
    return result

def sql(v):
    return 'NULL' if v is None else "N'"+str(v).replace("'","''")+"'"

def valor_alvo(k,v):
    return 'CONVERT(datetime,'+sql(v)+',126)' if k=='DataNascimento' and v else sql(v)

def gerar():
    text=SOURCE.read_text(encoding='utf-8-sig');parts=re.split(r'(?m)^(D\d{3}) — ',text)
    registros=[]
    for i in range(1,len(parts),2):
        ref,body=parts[i:i+2]
        origem=re.search(r'^Origem: (.+)$',body,re.M)[1].strip()
        content=body.split('DADOS PROPOSTOS PARA CONFERÊNCIA',1)[1].split('AVISOS:',1)[0]
        seg=re.split(r'(?m)^ALVO (\d+)\s*$',content)
        p=campos(seg[0]);alvos=[]
        for j in range(1,len(seg),2):
            a=campos(seg[j+1]);a['indice']=int(seg[j]);alvos.append(a)
        assert p['Secao']=='SOR' and p['Matricula']=='17213215'
        datetime.fromisoformat(p['DataPrevista'])
        for k,lim in [('Latitude',90),('Longitude',180)]:
            val=Decimal(p[k]);assert val.is_finite() and -lim<=val<=lim
            p[k]=str(val.quantize(Decimal('.0000001'),rounding=ROUND_HALF_UP))
        for a in alvos:
            if a.get('CPF'):
                a['CPF']=re.sub(r'\D','',a['CPF']);assert cpf_valido(a['CPF']),ref
            if a.get('DataNascimento'):a['DataNascimento']=datetime.strptime(a['DataNascimento'],'%d/%m/%Y').date().isoformat()
            # Nome é NOT NULL no esquema atual. Vazio não cria uma identidade compartilhada.
            if not a.get('Nome') or a['Nome'].upper()=='DESCONHECIDO':a['Nome']=''
            for k,limit in [('Nome',200),('Alcunha',200),('NomeMae',200),('NomePai',200),('RG',100)]:
                assert len(a.get(k) or '')<=limit,(ref,k)
        for k,limit in [('Endereco',1000),('UnidadeApoio',200),('OrdemServico',100),('NumeroMBA',100),('Link_Endereco_Alvo',2048)]:
            assert len(p.get(k) or '')<=limit,(ref,k)
        assert alvos and p['Endereco'] and p['Link_Endereco_Alvo']
        registros.append(dict(referencia=ref,origem=origem,planejamento=p,alvos=alvos))
    assert len(registros)==36 and len({r['origem'] for r in registros})==36
    assert sum(len(r['alvos']) for r in registros)==45
    OUT.mkdir(exist_ok=True)
    digest=hashlib.sha256(SOURCE.read_bytes()).hexdigest()
    # Snapshot preserva as edições manuais; o gerador de conferência não é executado.
    shutil.copyfile(SOURCE,OUT/'FonteConferida.txt')
    (OUT/'dados-conferidos.json').write_text(json.dumps({'sha256Fonte':digest,'registros':registros},ensure_ascii=False,indent=2),encoding='utf-8')
    comandos=["""SET XACT_ABORT ON;
DECLARE @Secao int, @Criador int, @P int, @A int, @Agora datetime = GETUTCDATE(), @Lock int;
EXEC @Lock = sys.sp_getapplock @Resource=N'ETL.Planejamentos.SOR', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
IF @Lock < 0 THROW 51000, 'Não foi possível bloquear a carga ETL.', 1;
IF (SELECT COUNT(*) FROM dbo.Sessao WHERE Nome=N'SOR') <> 1 THROW 51000, 'Seção SOR ausente ou ambígua.', 1;
IF (SELECT COUNT(*) FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215') <> 1 THROW 51000, 'Matrícula 17213215 ausente ou ambígua.', 1;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
"""]
    for r in registros:
        p=r['planejamento'];ref=r['referencia'];marker='ETL:SOR:DRIVE:'+re.search(r'/d/([\w-]+)',r['origem'])[1]
        notas=['Importação histórica conferida. Origem: '+r['origem']]
        for k in ['MBA','MP']:
            assert p.get(k) in ['Sim','Não',None],(ref,k,p.get(k))
            if p.get(k) is None:notas.append(k+' não informado no documento; indicador não marcado.')
        if p.get('NumeroMP'):notas.append('Número MP: '+p['NumeroMP'])
        titulo='Planejamento '+datetime.fromisoformat(p['DataPrevista']).strftime('%d-%m-%y')+' '+p['UnidadeApoio']+' - SOR - '
        comandos.append(f"""
-- {ref}: {r['origem']}
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo={sql(marker)}) > 1
    THROW 51000, 'Origem ETL duplicada: {ref}.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo={sql(marker)};
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,{sql(titulo)},{int(p.get('MBA')=='Sim')},{int(p.get('MP')=='Sim')},{sql(p.get('NumeroMBA'))},CONVERT(datetime,{sql(p['DataPrevista'])},126),N'Finalizado',{sql(p['OrdemServico'])},{sql(p['UnidadeApoio'])},{sql(marker)},{sql(p['Endereco'])},{sql(p['Endereco'])},{sql(p['Link_Endereco_Alvo'])},{p['Latitude']},{p['Longitude']},{sql(chr(10).join(notas))},@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo={sql(titulo)}+CONVERT(varchar(12),@P) WHERE ID=@P;
""")
        for a in r['alvos']:
            cpf=a.get('CPF');obs='Filiação conforme documento: '+a['FiliacaoTexto'] if a.get('FiliacaoTexto') else None
            comandos.append('    SET @A=NULL;')
            if cpf:
                comandos.append(f"""    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF={sql(cpf)}) > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga ({ref}).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF={sql(cpf)};""")
            vals=[valor_alvo(k,a.get(k)) for k in ['Nome','Alcunha','CPF','RG','DataNascimento','NomeMae','NomePai']]
            comandos.append('    IF @A IS NULL\n    BEGIN\n        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES ('+','.join(vals)+',@Agora);\n        SET @A=CONVERT(int,SCOPE_IDENTITY());\n    END')
            # Não apaga dados existentes com vazios da extração histórica.
            if cpf:
                assignments=','.join(k+'=COALESCE('+valor_alvo(k,a.get(k) or None)+','+k+')' for k in ['Nome','Alcunha','RG','DataNascimento','NomeMae','NomePai'])
                comandos.append('    ELSE UPDATE dbo.Alvo SET '+assignments+' WHERE ID=@A;')
            comandos.append(f"    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,{sql(ref+'-'+str(a['indice']))},{sql(obs)});")
        comandos.append('END;')
    script='\n'.join(comandos)
    (OUT/'CargaPlanejamentos.sql').write_text('-- Executar somente dentro de transação; a migration EF6 fornece a transação.\n'+script,encoding='utf-8')
    mig=ROOT/'SVG.Infra/Migrations'
    cs='''namespace SVG.Infra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    public partial class _'''+NAME+''' : DbMigration
    {
        public override void Up()
        {
            // Fonte conferida SHA256: '''+digest+'''
            // 36 planejamentos / 45 vínculos. Sem conexão ao banco durante a geração.
            Sql(@"'''+script.replace('"','""')+'''");
        }
        public override void Down()
        {
            // Pessoas reutilizadas por CPF podem ter vínculos posteriores; não excluir automaticamente.
            throw new NotSupportedException("Carga histórica: reversão exige revisão dos vínculos e restauração dos dados anteriores.");
        }
    }
}
'''
    (mig/(MID+'.cs')).write_text(cs,encoding='utf-8-sig')
    base='202612021200000_202612021200'
    designer=(mig/(base+'.Designer.cs')).read_text(encoding='utf-8-sig').replace(base,MID).replace('_202612021200','_'+NAME)
    (mig/(MID+'.Designer.cs')).write_text(designer,encoding='utf-8-sig')
    shutil.copyfile(mig/(base+'.resx'),mig/(MID+'.resx')) # Carga de dados: modelo EF inalterado.
    (OUT/'RevisaoCarga.txt').write_text('''CARGA ETL SOR — REVISÃO
36 planejamentos, 45 vínculos, 36 pares de coordenadas.
Fonte: FonteConferida.txt, cópia integral do documento editado pelo usuário.
Situação inicial: Finalizado. Nenhuma migration foi executada.
Seção resolvida por Nome=SOR; criador por matrícula normalizada 17213215. Ausência ou ambiguidade aborta a transação.
Tabelas escritas: Planejamento, Alvo, PlanejamentoAlvo. Não importa operadores, viaturas, imagens ou anexos.
17 alvos têm CPF: reutiliza registro existente com CPF igual, atualizando somente dados preenchidos. Duplicidade na base aborta.
28 alvos sem CPF: registros independentes; não mescla por nome. Dois sem nome ficam com string vazia porque o esquema atual é NOT NULL.
A apresentação DESCONHECIDO — [AlvoID] e a flexibilização geral do cadastro ainda são mudanças separadas da aplicação.
Campos MBA/MP ausentes ficam desmarcados por limitação dos booleanos atuais; a ausência é preservada em Particularidades, sem afirmar inexistência de mandado.
Número MP fica em Particularidades. Filiação sem papéis explícitos fica em Observacoes do vínculo.
Referência recebe o endereço textual conferido. Coordenadas arredondadas a 7 casas, conforme decimal(10,7) da base.
Idempotência: Objetivo guarda ETL:SOR:DRIVE:[ID de origem]. Uma origem já importada é ignorada, sem reaplicar alterações. Não remover esse marcador para reaplicar a carga.
Planejamentos semelhantes existentes sem esse marcador não são mesclados automaticamente.
Execução transacional padrão do EF6; bloqueio da carga e consultas com UPDLOCK/HOLDLOCK.
Down bloqueado: não excluir pessoas compartilhadas nem descartar atualizações posteriores. Reversão requer revisão e backup.
SQL avulso serve para revisão e exige transação explícita; preferir execução pela migration.
SHA256 da fonte: '''+digest+'\n',encoding='utf-8-sig')
    print(json.dumps({'planejamentos':len(registros),'vinculos':sum(len(r['alvos']) for r in registros),'semNome':sum(not a['Nome'] for r in registros for a in r['alvos']),'semCPF':sum(not a.get('CPF') for r in registros for a in r['alvos']),'migration':MID,'sha256Fonte':digest}))

if __name__=='__main__':gerar()
