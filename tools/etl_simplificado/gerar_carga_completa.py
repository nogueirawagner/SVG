"""Gera migration EF6 revisável, sem abrir conexão ao banco."""
import copy
import hashlib
import json
import re
import shutil
from collections import Counter
from datetime import datetime
from decimal import Decimal, ROUND_HALF_UP
from pathlib import Path

from correcoes_20261213 import EXCLUIDOS, FORA_CARGA
from soe_ii import cpf_ok

ROOT=Path(__file__).resolve().parents[2]
SOURCE=ROOT/'artifacts/etl-lote-completo-20261212/Consolidacao_Planejamentos.json'
OUT=ROOT/'artifacts/etl-lote-completo-20261212/carga'
NAME='202612131820'
MID=NAME+'000_'+NAME

def sql(value):
    return 'NULL' if value is None else "N'"+str(value).replace("'","''")+"'"

def target_value(key,value):
    return 'CONVERT(datetime,'+sql(value)+',126)' if key=='DataNascimento' and value else sql(value)

def generate():
    source=json.loads(SOURCE.read_text(encoding='utf8'))
    rows=copy.deepcopy([r for r in source['registros'] if r['referencia'] not in EXCLUIDOS|FORA_CARGA])
    assert len(rows)==120 and len({r['linkArquivoOrigem'] for r in rows})==120
    assert Counter(r['proposta']['Secao'] for r in rows)=={'SOR':36,'SOE II':84}
    for r in rows:
        p=r['proposta'];assert r['alvos'] and p['Endereco'] and p['Link_Endereco_Alvo'],r['referencia']
        assert not r.get('foraCargaMultiendereco'),r['referencia']
        p['Situacao']='Finalizado'
        p['Matricula']=re.sub(r'\D','',p['Matricula'])
        datetime.fromisoformat(p['DataPrevista'])
        for key,limit in [('Latitude',90),('Longitude',180)]:
            v=Decimal(str(p[key]));assert v.is_finite() and -limit<=v<=limit
            p[key]=str(v.quantize(Decimal('.0000001'),rounding=ROUND_HALF_UP))
        # Remove only empty bullet lines and trailing section numbers left by PDF extraction.
        p['Endereco']='\n'.join(line.strip(' •➢') for line in p['Endereco'].splitlines() if line.strip(' •➢'))
        p['Referencia']=p.get('Referencia') or p['Endereco']
        for key,limit in [('Endereco',1000),('Referencia',1000),('UnidadeApoio',200),('OrdemServico',100),('NumeroMBA',100),('Link_Endereco_Alvo',2048)]:
            assert len(p.get(key) or '')<=limit,(r['referencia'],key)
        for i,a in enumerate(r['alvos'],1):
            a['indice']=i
            if a.get('CPF'):
                a['CPF']=re.sub(r'\D','',a['CPF']);assert cpf_ok(a['CPF']),(r['referencia'],a['CPF'])
            if a.get('DataNascimento'):datetime.fromisoformat(a['DataNascimento'])
            if not a.get('Nome') or a['Nome'].upper()=='DESCONHECIDO':a['Nome']=''
            for key,limit in [('Nome',200),('Alcunha',200),('NomeMae',200),('NomePai',200),('RG',100)]:
                assert len(a.get(key) or '')<=limit,(r['referencia'],key)
    digest=hashlib.sha256(SOURCE.read_bytes()).hexdigest()
    OUT.mkdir(exist_ok=True)
    shutil.copyfile(SOURCE,OUT/'FonteConsolidada.json')
    shutil.copyfile(SOURCE.with_suffix('.txt'),OUT/'FonteConsolidada.txt')
    (OUT/'dados-carga.json').write_text(json.dumps(dict(sha256Fonte=digest,excluidos=sorted(EXCLUIDOS|FORA_CARGA),registros=rows),ensure_ascii=False,indent=2),encoding='utf8')
    commands=["""SET XACT_ABORT ON;
IF @@TRANCOUNT = 0 THROW 51000, 'A carga exige transação explícita (fornecida pela migration EF6).', 1;
DECLARE @Secao int, @Criador int, @P int, @A int, @Lock int, @Agora datetime = GETUTCDATE();
-- Compartilha o bloqueio com a carga SOR anterior.
EXEC @Lock = sys.sp_getapplock @Resource=N'ETL.Planejamentos.SOR', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
IF @Lock < 0 THROW 51000, 'Não foi possível bloquear a carga ETL.', 1;
"""]
    # Fail before inserting anything if production identifiers cannot be resolved uniquely.
    for section,matricula in sorted({(r['proposta']['Secao'],r['proposta']['Matricula']) for r in rows}):
        commands.append(f"""IF (SELECT COUNT(*) FROM dbo.Sessao WHERE Nome={sql(section)}) <> 1 THROW 51000, 'Seção ausente ou ambígua: {section}.', 1;
IF (SELECT COUNT(*) FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')={sql(matricula)}) <> 1 THROW 51000, 'Matrícula ausente ou ambígua: {matricula}.', 1;""")
    for r in rows:
        p=r['proposta'];ref=r['referencia'];fid=r['fileId']
        marker='ETL:'+p['Secao']+':DRIVE:'+fid
        notes=['Importação histórica: '+ref+'. Origem: '+r['linkArquivoOrigem']]
        for k in ('MBA','MP'):
            if p.get(k) is None:notes.append(k+' não informado; indicador não marcado.')
        if p.get('NumeroMP'):notes.append('Número MP: '+p['NumeroMP'])
        notes.extend('Ressalva da conferência: '+v for v in r.get('pendencias',[]))
        note='\n'.join(notes);assert len(note)<=8000
        title='Planejamento '+datetime.fromisoformat(p['DataPrevista']).strftime('%d-%m-%y')+' '+p['UnidadeApoio']+' - '+p['Secao']+' - '
        commands.append(f"""
-- {ref}: {r['linkArquivoOrigem']}
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome={sql(p['Secao'])};
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')={sql(p['Matricula'])};
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo={sql(marker)}) > 1
    THROW 51000, 'Origem ETL duplicada: {ref}.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo={sql(marker)};
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,{sql(title)},{int(bool(p.get('MBA')))},{int(bool(p.get('MP')))},{sql(p.get('NumeroMBA'))},CONVERT(datetime,{sql(p['DataPrevista'])},126),N'Finalizado',{sql(p['OrdemServico'])},{sql(p['UnidadeApoio'])},{sql(marker)},{sql(p['Endereco'])},{sql(p['Referencia'])},{sql(p['Link_Endereco_Alvo'])},{p['Latitude']},{p['Longitude']},{sql(note)},@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo={sql(title)}+CONVERT(varchar(12),@P) WHERE ID=@P;
""")
        for a in r['alvos']:
            cpf=a.get('CPF');obs=[]
            for key in ['FiliacaoTexto','NomeAlternativo','Naturalidade','Nacionalidade','Sexo']:
                if a.get(key):obs.append(key+': '+a[key])
            observation='\n'.join(obs) or None
            commands.append('    SET @A=NULL;')
            if cpf:
                commands.append(f"""    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF={sql(cpf)}) > 1 THROW 51000, 'CPF duplicado: {ref}. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF={sql(cpf)};""")
            vals=[target_value(k,a.get(k)) for k in ['Nome','Alcunha','CPF','RG','DataNascimento','NomeMae','NomePai']]
            commands.append('    IF @A IS NULL\n    BEGIN\n        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES ('+','.join(vals)+',@Agora);\n        SET @A=CONVERT(int,SCOPE_IDENTITY());\n    END')
            if cpf:
                assignments=','.join(k+'=COALESCE('+target_value(k,a.get(k) or None)+','+k+')' for k in ['Nome','Alcunha','RG','DataNascimento','NomeMae','NomePai'])
                commands.append('    ELSE UPDATE dbo.Alvo SET '+assignments+' WHERE ID=@A;')
            commands.append(f"    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,{sql(ref+'-'+str(a['indice']))},{sql(observation)});")
        commands.append(f"""END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: {ref}.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: {ref}. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;""")
    script='\n'.join(commands)
    (OUT/'CargaPlanejamentos.sql').write_text('-- SQL de revisão: exige transação; preferir aplicação pela migration EF6.\n'+script,encoding='utf8')
    mig=ROOT/'SVG.Infra/Migrations'
    cs='''namespace SVG.Infra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    public partial class _'''+NAME+''' : DbMigration
    {
        public override void Up()
        {
            // 120 planejamentos definitivos. Fonte SHA256: '''+digest+'''
            Sql(@"'''+script.replace('"','""')+'''");
        }
        public override void Down()
        {
            throw new NotSupportedException("Carga histórica: reversão exige revisão dos vínculos compartilhados e restauração dos dados anteriores.");
        }
    }
}
'''
    (mig/(MID+'.cs')).write_text(cs,encoding='utf-8-sig')
    base='202612111200000_202612111200'
    designer=(mig/(base+'.Designer.cs')).read_text(encoding='utf-8-sig').replace(base,MID).replace('_202612111200','_'+NAME)
    (mig/(MID+'.Designer.cs')).write_text(designer,encoding='utf-8-sig')
    shutil.copyfile(mig/(base+'.resx'),mig/(MID+'.resx'))
    stats=dict(planejamentos=len(rows),porSecao=dict(Counter(r['proposta']['Secao'] for r in rows)),vinculos=sum(len(r['alvos']) for r in rows),situacao='Finalizado',migration=MID,excluidos=sorted(EXCLUIDOS|FORA_CARGA))
    review=['CARGA HISTÓRICA — REVISÃO',json.dumps(stats,ensure_ascii=False,indent=2),
      'Nenhuma migration foi executada. Aplicação transacional pelo EF6.',
      'Inclui SOEII-016 e SOEII-026 conforme autorização explícita do usuário. Exclui SOEII-056, SOEII-057 e SOEII-069.',
      'Seção histórica resolvida por nome em Sessao. Criador por matrícula normalizada: SOR 17213215; SOE II 577642. IDs não são fixados.',
      'As 36 origens SOR usam os mesmos marcadores da migration anterior. Se já importadas, não criam novos planejamentos/alvos. Apenas finaliza eventual rascunho com marcador conhecido.',
      'Não remove nem altera migrations anteriores. A nova migration funciona após a carga SOR anterior e também respeita origens já existentes.',
      'Escreve somente Planejamento, Alvo e PlanejamentoAlvo. Não importa fotos, anexos, operadores ou viaturas.',
      'CPF válido normalizado: reutiliza o alvo e atualiza campos preenchidos, preservando valores existentes quando o histórico estiver vazio. Sem CPF: não mescla por nome ou RG.',
      'Observações de filiação sem rótulos, naturalidade, nacionalidade, sexo e nome alternativo ficam no vínculo. Ressalvas de conferência ficam em Particularidades.',
      'Coordenadas arredondadas a sete casas, conforme decimal(10,7). SOEII-018 mantém o ponto do link com ressalva de divergência de endereço.',
      'Datas/OS previamente confirmadas na aba ControleETL prevalecem para SOEII-042 e SOEII-059. INTRODUÇÃO e INFORMAÇÕES PRELIMINARES são interpretadas igualmente.',
      'Registros semelhantes sem marcador de importação não são mesclados automaticamente. Down bloqueado para evitar excluir pessoas compartilhadas.',
      'Fonte JSON SHA256: '+digest,'','RESSALVAS PRESERVADAS']
    for r in rows:
        if r.get('pendencias'):review.append(r['referencia']+': '+'; '.join(r['pendencias']))
    (OUT/'RevisaoCarga.txt').write_text('\n'.join(review)+'\n',encoding='utf8')
    print(json.dumps(stats,ensure_ascii=False,indent=2))

if __name__=='__main__':generate()
