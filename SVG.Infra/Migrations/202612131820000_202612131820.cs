namespace SVG.Infra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    public partial class _202612131820 : DbMigration
    {
        public override void Up()
        {
            // 120 planejamentos definitivos. Fonte SHA256: 4b37d9c5bafc319e72aab9e21b1226d4a46927fb0a9245373613060edd07c9c3
            Sql(@"SET XACT_ABORT ON;
IF @@TRANCOUNT = 0 THROW 51000, 'A carga exige transação explícita (fornecida pela migration EF6).', 1;
DECLARE @Secao int, @Criador int, @P int, @A int, @Lock int, @Agora datetime = GETUTCDATE();
-- Compartilha o bloqueio com a carga SOR anterior.
EXEC @Lock = sys.sp_getapplock @Resource=N'ETL.Planejamentos.SOR', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
IF @Lock < 0 THROW 51000, 'Não foi possível bloquear a carga ETL.', 1;

IF (SELECT COUNT(*) FROM dbo.Sessao WHERE Nome=N'SOE II') <> 1 THROW 51000, 'Seção ausente ou ambígua: SOE II.', 1;
IF (SELECT COUNT(*) FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642') <> 1 THROW 51000, 'Matrícula ausente ou ambígua: 577642.', 1;
IF (SELECT COUNT(*) FROM dbo.Sessao WHERE Nome=N'SOR') <> 1 THROW 51000, 'Seção ausente ou ambígua: SOR.', 1;
IF (SELECT COUNT(*) FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215') <> 1 THROW 51000, 'Matrícula ausente ou ambígua: 17213215.', 1;

-- ETL-001: https://drive.google.com/file/d/1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-001.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-11-26 CORPATRI - SOR - ',1,0,N'0711570-50.2026.8.07.0004',CONVERT(datetime,N'2026-11-19T05:00:00',126),N'Finalizado',N'205/2026',N'CORPATRI',N'ETL:SOR:DRIVE:1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn',N'SRIA I, QI 22 CONJUNTO R, CASA 34, GUARÁ/DF',N'SRIA I, QI 22 CONJUNTO R, CASA 34, GUARÁ/DF',N'https://maps.app.goo.gl/BE1QZBFw4mi6smax8',-15.8254469,-47.9870916,N'Importação histórica: ETL-001. Origem: https://drive.google.com/file/d/1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-11-26 CORPATRI - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'SÉRGIO MACIEL PINHEIRO',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-001-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-001.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-001. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-002: https://drive.google.com/file/d/1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-002.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 24-07-25 CORD - SOR - ',1,1,NULL,CONVERT(datetime,N'2025-07-24T03:50:00',126),N'Finalizado',N'146/2025',N'CORD',N'ETL:SOR:DRIVE:1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG',N'Rua da esperança quadra 01 lote 11 casa 44 - Condomínio Michelino - VALPARAÍSO
DE GOIÁS-GO',N'Rua da esperança quadra 01 lote 11 casa 44 - Condomínio Michelino - VALPARAÍSO
DE GOIÁS-GO',N'https://maps.app.goo.gl/DrqxQkbtQFF97ePL6',-16.1181909,-47.9924228,N'Importação histórica: ETL-002. Origem: https://drive.google.com/file/d/1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 24-07-25 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00095725113') > 1 THROW 51000, 'CPF duplicado: ETL-002. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00095725113';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PEDRO HENRIQUE DA SILVA SALES',N'CABRON',N'00095725113',N'2302011 SSP/DF',CONVERT(datetime,N'1985-01-18',126),N'Cleonice da Silva Sales',N'Deusvan Sales da Costa',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'PEDRO HENRIQUE DA SILVA SALES',Nome),Alcunha=COALESCE(N'CABRON',Alcunha),RG=COALESCE(N'2302011 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1985-01-18',126),DataNascimento),NomeMae=COALESCE(N'Cleonice da Silva Sales',NomeMae),NomePai=COALESCE(N'Deusvan Sales da Costa',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-002-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-002.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-002. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-003: https://drive.google.com/file/d/1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-003.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-04-25 CORD - SOR - ',1,0,NULL,CONVERT(datetime,N'2025-04-30T05:00:00',126),N'Finalizado',N'000/2025',N'CORD',N'ETL:SOR:DRIVE:1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G',N'QNM 21, conjunto L, casa 17 – Ceilândia/DF',N'QNM 21, conjunto L, casa 17 – Ceilândia/DF',N'https://maps.app.goo.gl/HGqN23BcnizKjGML6',-15.8246647,-48.0955666,N'Importação histórica: ETL-003. Origem: https://drive.google.com/file/d/1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-04-25 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-003-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-003.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-003. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-004: https://drive.google.com/file/d/1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-004.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-09-24 CORD - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-09-05T04:30:00',126),N'Finalizado',N'231/2024',N'CORD',N'ETL:SOR:DRIVE:1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx',N'QNN 18, Conjunto B, Casa 41, Ceilândia/DF',N'QNN 18, Conjunto B, Casa 41, Ceilândia/DF',N'https://maps.app.goo.gl/dmdAiuTN84aMp1v77',-15.8250833,-48.1144167,N'Importação histórica: ETL-004. Origem: https://drive.google.com/file/d/1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-09-24 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GABRIEL HENRIQUE ALVES DUQUE',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-004-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'LUIZ MIGUEL ALVES MARQUES',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-004-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-004.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-004. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-005: https://drive.google.com/file/d/1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-005.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-08-23 CORD - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-08-15T05:00:00',126),N'Finalizado',N'206/2023',N'CORD',N'ETL:SOR:DRIVE:1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o',N'Chácara 46, lote 18 – A, Colônia Agrícola Samambaia',N'Chácara 46, lote 18 – A, Colônia Agrícola Samambaia',N'https://goo.gl/maps/NnxDLhYS8FCsPhp46',-15.8190711,-48.0305517,N'Importação histórica: ETL-005. Origem: https://drive.google.com/file/d/1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-08-23 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GUILHERME BATISTA RODRIGUES CARDOSO',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-005-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RUTH ALVES GARCIA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-005-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-005.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-005. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-006: https://drive.google.com/file/d/1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-006.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-11-23 DECOR - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-11-28T04:00:00',126),N'Finalizado',N'316/2023',N'DECOR',N'ETL:SOR:DRIVE:1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v',N'AV FLORIANO PEIXOTO, QD 69-A LT FP 24 A, SETOR TRADICIONAL, PLANALTINA/DF.',N'AV FLORIANO PEIXOTO, QD 69-A LT FP 24 A, SETOR TRADICIONAL, PLANALTINA/DF.',N'https://maps.app.goo.gl/PwWXTouzVFinNUF1A',-15.6250556,-47.6598056,N'Importação histórica: ETL-006. Origem: https://drive.google.com/file/d/1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-11-23 DECOR - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00441288197') > 1 THROW 51000, 'CPF duplicado: ETL-006. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00441288197';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'THIAGO DA SILVA RODRIGUES',NULL,N'00441288197',N'2378570 SSP/DF',CONVERT(datetime,N'1984-11-01',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'THIAGO DA SILVA RODRIGUES',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2378570 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1984-11-01',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-006-1',N'FiliacaoTexto: PEDRO JAIME RODRIGUES DE ALMEIDA; ANA LUIZA CONCEICAO DA SILVA');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-006.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-006. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-007: https://drive.google.com/file/d/1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-007.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 18-05-23 DECOR - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-05-18T05:00:00',126),N'Finalizado',N'123/2023',N'DECOR',N'ETL:SOR:DRIVE:1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr',N'QND 02, Lote 10, Taguatinga - DF',N'QND 02, Lote 10, Taguatinga - DF',N'https://goo.gl/maps/hWSGV5AfUB7GQc1o6?coh=178572&entry=tt',-15.8145556,-48.0635833,N'Importação histórica: ETL-007. Origem: https://drive.google.com/file/d/1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 18-05-23 DECOR - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'HUGO LEONARDO GONZALLES LOPES',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-007-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-007.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-007. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-008: https://drive.google.com/file/d/1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-008.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-07-23 DPCA - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-07-26T04:00:00',126),N'Finalizado',N'192/2023',N'DPCA',N'ETL:SOR:DRIVE:1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA',N'Quadra 02, conj. D, casa 12, Condomínio Vencedor, Sol Nascente/DF',N'Quadra 02, conj. D, casa 12, Condomínio Vencedor, Sol Nascente/DF',N'https://goo.gl/maps/EyZsQTcjrdVQhZsU6',-15.8118889,-48.1437500,N'Importação histórica: ETL-008. Origem: https://drive.google.com/file/d/1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-07-23 DPCA - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MAYKSSON MILLER CANTANHÊDE SILVA',NULL,NULL,N'3028337',CONVERT(datetime,N'1993-08-31',126),N'Antonia Maria Cantanhêde Reis',N'Marcos Antônio da Silva',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-008-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-008.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-008. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-009: https://drive.google.com/file/d/1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-009.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 29-08-22 P38 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-08-29T03:50:00',126),N'Finalizado',N'000/2022',N'P38',N'ETL:SOR:DRIVE:1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg',N'QCS 202, cj N, ""CASA DA ESQUINA"", SHSN.',N'QCS 202, cj N, ""CASA DA ESQUINA"", SHSN.',N'https://goo.gl/maps/syoEr5gbwkT9dwV29',-15.8250556,-48.1317778,N'Importação histórica: ETL-009. Origem: https://drive.google.com/file/d/1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg/view
MBA não informado; indicador não marcado.
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 29-08-22 P38 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'90899970591') > 1 THROW 51000, 'CPF duplicado: ETL-009. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'90899970591';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Arlan Cotrim dos Santos',NULL,N'90899970591',N'4.272.793 DF',CONVERT(datetime,N'1976-02-28',126),N'Vera Alice Cotrim dos Santos',N'Sidney Mascarenhas dos Santos',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Arlan Cotrim dos Santos',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'4.272.793 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1976-02-28',126),DataNascimento),NomeMae=COALESCE(N'Vera Alice Cotrim dos Santos',NomeMae),NomePai=COALESCE(N'Sidney Mascarenhas dos Santos',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-009-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-009.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-009. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-010: https://drive.google.com/file/d/1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-010.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-07-22 P38 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-07-08T04:00:00',126),N'Finalizado',N'000/2022',N'P38',N'ETL:SOR:DRIVE:1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL',N'QR 619 cj. 5 casa 21 – Samambaia Sul.',N'QR 619 cj. 5 casa 21 – Samambaia Sul.',N'https://goo.gl/maps/pA2g5cbiHEpuXWge9',-15.8787222,-48.1236944,N'Importação histórica: ETL-010. Origem: https://drive.google.com/file/d/1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL/view
MBA não informado; indicador não marcado.
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-07-22 P38 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Charles Wilker da Silva Moreira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-010-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-010.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-010. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-011: https://drive.google.com/file/d/1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-011.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-10-26 P33 - SOR - ',0,1,NULL,CONVERT(datetime,N'2026-10-28T04:30:00',126),N'Finalizado',N'000/2026',N'P33',N'ETL:SOR:DRIVE:1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu',N'QR 303, Conjunto F, Lote 6, Santa Maria/DF',N'QR 303, Conjunto F, Lote 6, Santa Maria/DF',N'https://maps.app.goo.gl/U2eM3evLgPqs3sGE9',-16.0365596,-48.0293822,N'Importação histórica: ETL-011. Origem: https://drive.google.com/file/d/1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu/view
Número MP: 0765191-05.2025.8.07.0001.01.0002-26',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-10-26 P33 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08100058164') > 1 THROW 51000, 'CPF duplicado: ETL-011. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08100058164';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'NAYARA PEREIRA NETO',NULL,N'08100058164',NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'NAYARA PEREIRA NETO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-011-1',NULL);
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04423486148') > 1 THROW 51000, 'CPF duplicado: ETL-011. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04423486148';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RODRIGO ALVES LIMA',N'PIVETE',N'04423486148',NULL,CONVERT(datetime,N'2002-04-05',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RODRIGO ALVES LIMA',Nome),Alcunha=COALESCE(N'PIVETE',Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2002-04-05',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-011-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-011.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-011. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-012: https://drive.google.com/file/d/1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-012.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-09-24 P18 - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-09-19T04:00:00',126),N'Finalizado',N'248/2024',N'P18',N'ETL:SOR:DRIVE:1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9',N'Rua 19, Chácara 310, casa 08, Vila São José, Vicente Pires/DF.',N'Rua 19, Chácara 310, casa 08, Vila São José, Vicente Pires/DF.',N'https://maps.app.goo.gl/aiwPBzd4dRPv35LG7',-15.8044444,-48.0526111,N'Importação histórica: ETL-012. Origem: https://drive.google.com/file/d/1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-09-24 P18 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DANIEL PEREIRA DA SILVA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-012-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ROBERT CAUAN CORTES PEREIRA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-012-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-012.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-012. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-013: https://drive.google.com/file/d/1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-013.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 20-12-23 P18 - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-12-20T05:00:00',126),N'Finalizado',N'347/2023',N'P18',N'ETL:SOR:DRIVE:1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd',N'Chácara Nossa Senhora Aparecida, nº 9, bairro Capão da Onça, Gleba 05, Brazlândia/DF.
(Conferir no mandado)',N'Chácara Nossa Senhora Aparecida, nº 9, bairro Capão da Onça, Gleba 05, Brazlândia/DF.
(Conferir no mandado)',N'https://maps.app.goo.gl/TgcWJSKuQGWUnCRs8',-15.6457778,-48.1888889,N'Importação histórica: ETL-013. Origem: https://drive.google.com/file/d/1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 20-12-23 P18 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Ronaldo de Oliveira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-013-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Pedro Henrique Viegas de Oliveira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-013-2',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Paulo Vitor Viegas de Oliveira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-013-3',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-013.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-013. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-014: https://drive.google.com/file/d/1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-014.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 21-01-22 P35 - SOR - ',1,1,NULL,CONVERT(datetime,N'2022-01-21T03:25:00',126),N'Finalizado',N'000/2022',N'P35',N'ETL:SOR:DRIVE:1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i',N'Qd. 57, Lt. 03, Jardim Palmeiras, Planaltina/GO',N'Qd. 57, Lt. 03, Jardim Palmeiras, Planaltina/GO',N'https://goo.gl/maps/btRbCNtBgrT2Jmff6',-15.4755833,-47.5832778,N'Importação histórica: ETL-014. Origem: https://drive.google.com/file/d/1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 21-01-22 P35 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Eliel Couto Franco',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-014-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-014.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-014. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-015: https://drive.google.com/file/d/1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-015.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 22-05-24 P27 - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-05-22T05:30:00',126),N'Finalizado',N'130/2024',N'P27',N'ETL:SOR:DRIVE:1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY',N'Quadra 508, Conjunto 14, Casa 33 – Recanto das Emas.',N'Quadra 508, Conjunto 14, Casa 33 – Recanto das Emas.',N'https://maps.app.goo.gl/67Dj3vT5CKoehofa8',-15.9253056,-48.0993611,N'Importação histórica: ETL-015. Origem: https://drive.google.com/file/d/1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 22-05-24 P27 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Erick Ricardo',N'BUGAI',NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-015-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-015.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-015. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-016: https://drive.google.com/file/d/1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-016.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 23-10-26 P26 - SOR - ',1,0,N'Processo n.º 0733634-97.2025.8.07.0001',CONVERT(datetime,N'2026-10-23T04:30:00',126),N'Finalizado',N'000/2026',N'P26',N'ETL:SOR:DRIVE:1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q',N'QR 827, Chácara Morro do Sabão (coord. -15.8848787107737, -48.140549366986114), Samambaia DF',N'QR 827, Chácara Morro do Sabão (coord. -15.8848787107737, -48.140549366986114), Samambaia DF',N'https://maps.app.goo.gl/QZbcSHEGpiCYnJmT6',-15.8848889,-48.1405556,N'Importação histórica: ETL-016. Origem: https://drive.google.com/file/d/1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 23-10-26 P26 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JAIRO SOARES SANTANA NETO',NULL,NULL,NULL,CONVERT(datetime,N'1996-08-02',126),N'PATRICIA PIRES BRASIL',N'ELIAS DE SOUZA SANTANA',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-016-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-016.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-016. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-017: https://drive.google.com/file/d/1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-017.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 29-01-25 P26 - SOR - ',1,0,NULL,CONVERT(datetime,N'2025-01-29T05:10:00',126),N'Finalizado',N'000/2025',N'P26',N'ETL:SOR:DRIVE:1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ',N'QR 803, Conjunto 11, Casa 08, Recanto das Emas - DF',N'QR 803, Conjunto 11, Casa 08, Recanto das Emas - DF',N'https://maps.app.goo.gl/hSkCyX6HFGDfgKqQ9',-15.9233933,-48.0555969,N'Importação histórica: ETL-017. Origem: https://drive.google.com/file/d/1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 29-01-25 P26 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'WILLIAM SILVA MIRANDA',N'CHUCHU',NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-017-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-017.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-017. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-018: https://drive.google.com/file/d/1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-018.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 09-06-24 P26 - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-06-09T05:30:00',126),N'Finalizado',N'216/2024',N'P26',N'ETL:SOR:DRIVE:1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w',N'QR 211, conjunto 4, lote 07, Samambaia Norte/DF',N'QR 211, conjunto 4, lote 07, Samambaia Norte/DF',N'https://maps.app.goo.gl/TByVJRdMFWcz45ci9',-15.8811937,-48.1058458,N'Importação histórica: ETL-018. Origem: https://drive.google.com/file/d/1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 09-06-24 P26 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07305091170') > 1 THROW 51000, 'CPF duplicado: ETL-018. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07305091170';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ANDRE CHRISTIAN ALVES DA SILVA',NULL,N'07305091170',N'3728371 SSP/DF',CONVERT(datetime,N'2001-04-07',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ANDRE CHRISTIAN ALVES DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3728371 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-04-07',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-018-1',N'FiliacaoTexto: Carla Alves da Silva e José Damião da Silva');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-018.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-018. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-019: https://drive.google.com/file/d/1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-019.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-06-22 P19 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-06-30T03:30:00',126),N'Finalizado',N'000/2022',N'P19',N'ETL:SOR:DRIVE:1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv',N'Rua Amazonas; QD 26, lote 24/18 - Chácara Araguaia.',N'Rua Amazonas; QD 26, lote 24/18 - Chácara Araguaia.',N'https://goo.gl/maps/X5WNJPe6M1ZjFsyL6',-16.0975000,-48.0337500,N'Importação histórica: ETL-019. Origem: https://drive.google.com/file/d/1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv/view
MBA não informado; indicador não marcado.
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-06-22 P19 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'17016311805') > 1 THROW 51000, 'CPF duplicado: ETL-019. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'17016311805';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Jonilson Santana de Oliveira',NULL,N'17016311805',N'2.373.040 DF',CONVERT(datetime,N'1973-09-20',126),N'Neliene Santana de Oliveira',N'João Cirilo de Oliveira',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Jonilson Santana de Oliveira',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.373.040 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1973-09-20',126),DataNascimento),NomeMae=COALESCE(N'Neliene Santana de Oliveira',NomeMae),NomePai=COALESCE(N'João Cirilo de Oliveira',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-019-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-019.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-019. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-020: https://drive.google.com/file/d/1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-020.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-04-22 P16 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-04-26T03:30:00',126),N'Finalizado',N'000/2022',N'P16',N'ETL:SOR:DRIVE:1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS',N'RESIDENCIAL NOVA ESPERANÇA, MÓDULO M, CASA 16 – PLANALTINA/DF.',N'RESIDENCIAL NOVA ESPERANÇA, MÓDULO M, CASA 16 – PLANALTINA/DF.',N'https://goo.gl/maps/ChG7CfYAE4H19YGe6',-15.6062778,-47.6822222,N'Importação histórica: ETL-020. Origem: https://drive.google.com/file/d/1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS/view
MBA não informado; indicador não marcado.
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-04-22 P16 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'João Vitor Esteves Soares',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-020-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-020.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-020. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-021: https://drive.google.com/file/d/1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-021.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-02-25 P15 - SOR - ',1,1,NULL,CONVERT(datetime,N'2025-02-05T04:00:00',126),N'Finalizado',N'22/2025',N'P15',N'ETL:SOR:DRIVE:1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE',N'Rua 10, Chácara 179, lote 47/48, apartamento 107, Vicente Pires, Brasília/DF
(CONFIRMAR NO LOCAL)',N'Rua 10, Chácara 179, lote 47/48, apartamento 107, Vicente Pires, Brasília/DF
(CONFIRMAR NO LOCAL)',N'https://maps.app.goo.gl/QBGBYQAdYRvo4iS38',-15.7987778,-48.0162500,N'Importação histórica: ETL-021. Origem: https://drive.google.com/file/d/1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-02-25 P15 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01861843100') > 1 THROW 51000, 'CPF duplicado: ETL-021. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01861843100';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Maicon William de Oliveira Araújo',NULL,N'01861843100',N'2.630.971 DF',CONVERT(datetime,N'1985-10-25',126),N'Gracilene de Oliveira De Araújo',N'Gelson Galdino de Araújo',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Maicon William de Oliveira Araújo',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.630.971 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1985-10-25',126),DataNascimento),NomeMae=COALESCE(N'Gracilene de Oliveira De Araújo',NomeMae),NomePai=COALESCE(N'Gelson Galdino de Araújo',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-021-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-021.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-021. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-022: https://drive.google.com/file/d/1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-022.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 13-05-25 P14 - SOR - ',1,1,NULL,CONVERT(datetime,N'2025-05-13T04:00:00',126),N'Finalizado',N'000/2025',N'P14',N'ETL:SOR:DRIVE:1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ',N'Quadra 32, Chácara 02 – Pedregal, Novo Gama/GO',N'Quadra 32, Chácara 02 – Pedregal, Novo Gama/GO',N'https://maps.app.goo.gl/nA54QZcjNishWEmo7',-16.1031111,-48.0241389,N'Importação histórica: ETL-022. Origem: https://drive.google.com/file/d/1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 13-05-25 P14 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'VANDERCI PEREIRA DE SOUZA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-022-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-022.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-022. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-023: https://drive.google.com/file/d/15qhrLhBQpXev4uew-59Oyhi00j1qz8o8/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:15qhrLhBQpXev4uew-59Oyhi00j1qz8o8') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-023.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:15qhrLhBQpXev4uew-59Oyhi00j1qz8o8';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 02-06-23 P14 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-06-02T04:30:00',126),N'Finalizado',N'140/2023',N'P14',N'ETL:SOR:DRIVE:15qhrLhBQpXev4uew-59Oyhi00j1qz8o8',N'Rua 67 Qd. 154 Lote 3, Parque Estrela Dalva, Santo Antonio do Descoberto, Goiás.',N'Rua 67 Qd. 154 Lote 3, Parque Estrela Dalva, Santo Antonio do Descoberto, Goiás.',N'https://goo.gl/maps/evQq1oHwP5kFSjDB8?coh=178572&entry=tt',-15.9308889,-48.2972778,N'Importação histórica: ETL-023. Origem: https://drive.google.com/file/d/15qhrLhBQpXev4uew-59Oyhi00j1qz8o8/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 02-06-23 P14 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JEOVA LOPES DA CRUZ',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-023-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-023.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-023. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-024: https://drive.google.com/file/d/1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-024.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 14-10-26 P12 - SOR - ',1,0,NULL,CONVERT(datetime,N'2026-10-14T04:30:00',126),N'Finalizado',N'178/2026',N'P12',N'ETL:SOR:DRIVE:1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo',N'QSC 19, Chácara 27, Conjunto N, Lote 24 – Taguatinga/DF',N'QSC 19, Chácara 27, Conjunto N, Lote 24 – Taguatinga/DF',N'https://maps.app.goo.gl/RggsKxnEywLwT78K7',-15.8438889,-48.0654722,N'Importação histórica: ETL-024. Origem: https://drive.google.com/file/d/1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 14-10-26 P12 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'10162835124') > 1 THROW 51000, 'CPF duplicado: ETL-024. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'10162835124';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'FELIPE GUSTAVO CARDOSO DA CONCEIÇÃO',NULL,N'10162835124',NULL,CONVERT(datetime,N'2008-06-03',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'FELIPE GUSTAVO CARDOSO DA CONCEIÇÃO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2008-06-03',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-024-1',N'FiliacaoTexto: Luzenir Cardoso de Carvalho');
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71414089163') > 1 THROW 51000, 'CPF duplicado: ETL-024. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71414089163';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ALEXANDRE CARDOSO DA CONCEIÇÃO',NULL,N'71414089163',NULL,CONVERT(datetime,N'2001-11-03',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ALEXANDRE CARDOSO DA CONCEIÇÃO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-11-03',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-024-2',N'FiliacaoTexto: Luzenir Cardoso de Carvalho');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-024.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-024. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-025: https://drive.google.com/file/d/1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-025.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 04-12-25 P12 - SOR - ',1,0,NULL,CONVERT(datetime,N'2025-12-04T05:00:00',126),N'Finalizado',N'000/2025',N'P12',N'ETL:SOR:DRIVE:1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa',N'Quadra 17, lote 16A - Vila Montes Claros II - Santo Antônio do Descoberto/GO.',N'Quadra 17, lote 16A - Vila Montes Claros II - Santo Antônio do Descoberto/GO.',N'https://maps.app.goo.gl/i17kAqtp7dytg51b9',-15.9578953,-48.2584560,N'Importação histórica: ETL-025. Origem: https://drive.google.com/file/d/1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 04-12-25 P12 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07366968145') > 1 THROW 51000, 'CPF duplicado: ETL-025. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07366968145';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'LUCAS FELIPE PEREIRA',NULL,N'07366968145',N'3741741 SSP/DF',CONVERT(datetime,N'1997-11-05',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'LUCAS FELIPE PEREIRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3741741 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1997-11-05',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-025-1',N'FiliacaoTexto: Lucilene Laiane Amarante Silva e Cleilton Alberto Pereira');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-025.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-025. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-026: https://drive.google.com/file/d/1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-026.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 12-07-22 P11 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-07-12T04:00:00',126),N'Finalizado',N'000/2022',N'P11',N'ETL:SOR:DRIVE:1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM',N'QN 1, CONJ 23, CASA 16',N'QN 1, CONJ 23, CASA 16',N'https://goo.gl/maps/PCg81Cu5GHk6tzET8',-15.8795556,-48.0026389,N'Importação histórica: ETL-026. Origem: https://drive.google.com/file/d/1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM/view
MBA não informado; indicador não marcado.
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 12-07-22 P11 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'WANDERSON FERNANDO DA COSTA',NULL,NULL,NULL,CONVERT(datetime,N'1995-05-31',126),N'Marlene Maria da Costa',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-026-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-026.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-026. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-027: https://drive.google.com/file/d/1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-027.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-11-23 P9 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-11-08T05:00:00',126),N'Finalizado',N'207/2023',N'P9',N'ETL:SOR:DRIVE:1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z',N'QNN 20, conjunto F, casa 21 – Guariroba/DF',N'QNN 20, conjunto F, casa 21 – Guariroba/DF',N'https://maps.app.goo.gl/C7jSp15Jy4RhTr4s8',-15.8293611,-48.1121667,N'Importação histórica: ETL-027. Origem: https://drive.google.com/file/d/1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-11-23 P9 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'',NULL,NULL,N'2750188 SSPDF',CONVERT(datetime,N'1993-11-28',126),N'Monica Valeria Araujo Oliviera Scapim',N'Mauro Cesar Scapim',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-027-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-027.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-027. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-028: https://drive.google.com/file/d/1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-028.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-10-23 P9 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-10-05T05:00:00',126),N'Finalizado',N'258/2023',N'P9',N'ETL:SOR:DRIVE:1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P',N'Quadra 5, conjunto H, casa 21 – VARJÃO/DF',N'Quadra 5, conjunto H, casa 21 – VARJÃO/DF',N'https://maps.app.goo.gl/Zcyg7MGsLFEfjekE7',-15.7086148,-47.8753215,N'Importação histórica: ETL-028. Origem: https://drive.google.com/file/d/1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-10-23 P9 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08738075105') > 1 THROW 51000, 'CPF duplicado: ETL-028. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08738075105';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Ana Carolina de Jesus Silva',NULL,N'08738075105',N'3.606.659 DF',CONVERT(datetime,N'2000-02-19',126),N'Pedrolina de Jesus Soares',N'José Augustinho da Silva',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Ana Carolina de Jesus Silva',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3.606.659 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2000-02-19',126),DataNascimento),NomeMae=COALESCE(N'Pedrolina de Jesus Soares',NomeMae),NomePai=COALESCE(N'José Augustinho da Silva',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-028-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-028.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-028. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-029: https://drive.google.com/file/d/1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-029.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 31-07-23 P8 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-07-31T05:30:00',126),N'Finalizado',N'195/2023',N'P8',N'ETL:SOR:DRIVE:1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk',N'Rua 04, Chácara 28 B, Casa 39 B, Condomínio Shalom, Vicente Pires/DF.',N'Rua 04, Chácara 28 B, Casa 39 B, Condomínio Shalom, Vicente Pires/DF.',N'https://goo.gl/maps/2RQtuS4aX3CY5NjV9',-15.8125833,-48.0395556,N'Importação histórica: ETL-029. Origem: https://drive.google.com/file/d/1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 31-07-23 P8 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70304246115') > 1 THROW 51000, 'CPF duplicado: ETL-029. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70304246115';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELIELSON ALVES DA SILVA',NULL,N'70304246115',N'1669006 SSP/DF',CONVERT(datetime,N'1980-03-17',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELIELSON ALVES DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'1669006 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1980-03-17',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-029-1',N'FiliacaoTexto: Maria Do Socorro Silva e Manoel Luiz da Silva');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-029.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-029. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-030: https://drive.google.com/file/d/1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-030.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-10-25 P2 - SOR - ',0,1,NULL,CONVERT(datetime,N'2025-10-15T03:40:00',126),N'Finalizado',N'182/2025',N'P2',N'ETL:SOR:DRIVE:1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb',N'CONDOMÍNIO PORTO RICO, QUADRA 27, LOTE 13 – SANTA MARIA/DF.',N'CONDOMÍNIO PORTO RICO, QUADRA 27, LOTE 13 – SANTA MARIA/DF.',N'https://maps.app.goo.gl/XifU5d7ksiHCfxrQ8',-16.0425000,-48.0158056,N'Importação histórica: ETL-030. Origem: https://drive.google.com/file/d/1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb/view
MBA não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-10-25 P2 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07659524160') > 1 THROW 51000, 'CPF duplicado: ETL-030. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07659524160';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RHAMYNNE SCHINYDER ARAUJO BANGUIS',NULL,N'07659524160',NULL,CONVERT(datetime,N'2001-09-01',126),N'ELIZABETE PEREIRA DE ARAUJO',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RHAMYNNE SCHINYDER ARAUJO BANGUIS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-09-01',126),DataNascimento),NomeMae=COALESCE(N'ELIZABETE PEREIRA DE ARAUJO',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-030-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-030.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-030. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-031: https://drive.google.com/file/d/1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-031.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 20-04-22 P2 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-04-20T04:10:00',126),N'Finalizado',N'000/2022',N'P2',N'ETL:SOR:DRIVE:1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ',N'QUADRA 3 – CONJUNTO 04 – CASA 15 – DNOCS',N'QUADRA 3 – CONJUNTO 04 – CASA 15 – DNOCS',N'https://goo.gl/maps/mX1cxEACtkWLmSno9',-15.6645278,-47.7982500,N'Importação histórica: ETL-031. Origem: https://drive.google.com/file/d/1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ/view
MBA não informado; indicador não marcado.
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 20-04-22 P2 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JONATHAN LOPES FONTENELE',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-031-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-031.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-031. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-032: https://drive.google.com/file/d/1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-032.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 13-10-26 P20 - SOR - ',1,0,NULL,CONVERT(datetime,N'2026-10-13T11:00:00',126),N'Finalizado',N'175/2026',N'P20',N'ETL:SOR:DRIVE:1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S',N'Fundos das Chácaras',N'Fundos das Chácaras',N'https://maps.app.goo.gl/2ryMfXbc9TJmLZDs9',-16.0017471,-48.0658485,N'Importação histórica: ETL-032. Origem: https://drive.google.com/file/d/1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 13-10-26 P20 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03983997198') > 1 THROW 51000, 'CPF duplicado: ETL-032. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03983997198';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PHILIPE MOREIRA DE FREITAS',N'FALCÃO',N'03983997198',N'2.918.217 SSP/DF',CONVERT(datetime,N'1992-08-08',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'PHILIPE MOREIRA DE FREITAS',Nome),Alcunha=COALESCE(N'FALCÃO',Alcunha),RG=COALESCE(N'2.918.217 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1992-08-08',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-032-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'KAUE RODRIGUES BORGES',N'BEIÇO',NULL,N'4.345.800 SSP/DF',CONVERT(datetime,N'2007-11-20',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-032-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-032.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-032. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-033: https://drive.google.com/file/d/1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-033.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-09-26 P20 - SOR - ',1,0,NULL,CONVERT(datetime,N'2026-09-30T05:00:00',126),N'Finalizado',N'166/2026',N'P20',N'ETL:SOR:DRIVE:1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7',N'Rua das Figueiras Gleba B CH. 16 Lt. 13, RESIDENCIAL IPÊ, Ponte Alta, Gama/DF.',N'Rua das Figueiras Gleba B CH. 16 Lt. 13, RESIDENCIAL IPÊ, Ponte Alta, Gama/DF.',N'https://maps.app.goo.gl/aSzLxE5HcZQ7K9Sc9',-15.9606182,-48.0316375,N'Importação histórica: ETL-033. Origem: https://drive.google.com/file/d/1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7/view
MP não informado; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-09-26 P20 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MATHEUS CARVALHO SANDES',NULL,NULL,N'3500732 SSP/DF',CONVERT(datetime,N'1997-02-09',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-033-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-033.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-033. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-034: https://drive.google.com/file/d/17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-034.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 04-09-26 P24 - SOR - ',1,1,N'0719329-74.2026.8.07.0001',CONVERT(datetime,N'2026-09-04T04:15:00',126),N'Finalizado',N'154/2026',N'P24',N'ETL:SOR:DRIVE:17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU',N'QNR 5, Conjunto K, Lote 8, Ceilândia/DF',N'QNR 5, Conjunto K, Lote 8, Ceilândia/DF',N'https://maps.app.goo.gl/EwXi6ycYdfJicNnD6',-15.7964167,-48.1621111,N'Importação histórica: ETL-034. Origem: https://drive.google.com/file/d/17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 04-09-26 P24 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06262002103') > 1 THROW 51000, 'CPF duplicado: ETL-034. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06262002103';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELIAS JOSÉ GONCALVES',N'DENTÃO',N'06262002103',N'3344864 SSP/DF',CONVERT(datetime,N'1993-11-03',126),N'NAIR LUIZ GONÇALVES',N'AECIO JOSE GONÇALVES',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELIAS JOSÉ GONCALVES',Nome),Alcunha=COALESCE(N'DENTÃO',Alcunha),RG=COALESCE(N'3344864 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1993-11-03',126),DataNascimento),NomeMae=COALESCE(N'NAIR LUIZ GONÇALVES',NomeMae),NomePai=COALESCE(N'AECIO JOSE GONÇALVES',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-034-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-034.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-034. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-035: https://drive.google.com/file/d/1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-035.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 31-03-23 P24 - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-03-31T04:15:00',126),N'Finalizado',N'000/2023',N'P24',N'ETL:SOR:DRIVE:1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM',N'QNO 9, CONJUNTO C, LOTE 35, CEILÂNDIA',N'QNO 9, CONJUNTO C, LOTE 35, CEILÂNDIA',N'https://goo.gl/maps/JnNSiYpfW6vfJRf17',-15.8006111,-48.1269167,N'Importação histórica: ETL-035. Origem: https://drive.google.com/file/d/1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 31-03-23 P24 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RAFAEL MONTEIRO QUARESMA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-035-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RAYANE RODRIGUES SILVA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-035-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-035.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-035. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- ETL-036: https://drive.google.com/file/d/1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF') > 1
    THROW 51000, 'Origem ETL duplicada: ETL-036.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-04-22 P24 - SOR - ',1,1,NULL,CONVERT(datetime,N'2022-04-08T03:00:00',126),N'Finalizado',N'000/2022',N'P24',N'ETL:SOR:DRIVE:1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF',N'QR 1033, Conjunto 01, Casa 23, Samambaia/DF',N'QR 1033, Conjunto 01, Casa 23, Samambaia/DF',N'https://goo.gl/maps/m56rtJwe4Ut3NdcM7',-15.8872778,-48.1490000,N'Importação histórica: ETL-036. Origem: https://drive.google.com/file/d/1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-04-22 P24 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05459584159') > 1 THROW 51000, 'CPF duplicado: ETL-036. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05459584159';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RUBEM LINO RAMOS',NULL,N'05459584159',NULL,CONVERT(datetime,N'1996-02-28',126),N'Creunice Lino da Silva',N'Augusto Saldanha Ramos Neto',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RUBEM LINO RAMOS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1996-02-28',126),DataNascimento),NomeMae=COALESCE(N'Creunice Lino da Silva',NomeMae),NomePai=COALESCE(N'Augusto Saldanha Ramos Neto',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'ETL-036-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: ETL-036.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: ETL-036. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-001: https://drive.google.com/file/d/1OOsqavviSu4HYN_IVThVNkulGQbElflu/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1OOsqavviSu4HYN_IVThVNkulGQbElflu') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-001.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1OOsqavviSu4HYN_IVThVNkulGQbElflu';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 17-12-24 P5 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-12-17T04:30:00',126),N'Finalizado',N'321/2024',N'P5',N'ETL:SOE II:DRIVE:1OOsqavviSu4HYN_IVThVNkulGQbElflu',N'Quadra 61, Rua 50, Lote 22, ESTRUTURAL/DF',N'Quadra 61, Rua 50, Lote 22, ESTRUTURAL/DF',N'https://maps.app.goo.gl/f3pAKs2Jx1jndP3j6',-15.7824010,-47.9812620,N'Importação histórica: SOEII-001. Origem: https://drive.google.com/file/d/1OOsqavviSu4HYN_IVThVNkulGQbElflu/view
Ressalva da conferência: Unidade divergente: conteúdo P5; planilha P8.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 17-12-24 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ESMAEL PEREIRA DA SILVA',NULL,NULL,N'3250556 SSP/DF',NULL,N'Maria de Jesus De Oliveira Silva',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-001-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-001.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-001. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-002: https://drive.google.com/file/d/15HjnnX-csuSVV8YIyWnitXKDFh4qGMCK/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:15HjnnX-csuSVV8YIyWnitXKDFh4qGMCK') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-002.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:15HjnnX-csuSVV8YIyWnitXKDFh4qGMCK';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 13-12-24 P19 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-12-13T05:00:00',126),N'Finalizado',N'317/2024',N'P19',N'ETL:SOE II:DRIVE:15HjnnX-csuSVV8YIyWnitXKDFh4qGMCK',N'FAZENDINHA, CONJUNTO B CASA 24, SETOR HABITACIONAL SOL NASCENTE,
CEILÂNDIA/DF',N'FAZENDINHA, CONJUNTO B CASA 24, SETOR HABITACIONAL SOL NASCENTE,
CEILÂNDIA/DF
•',N'https://maps.app.goo.gl/nyebQB9hK3htbK7E6',-15.8290540,-48.1607690,N'Importação histórica: SOEII-002. Origem: https://drive.google.com/file/d/15HjnnX-csuSVV8YIyWnitXKDFh4qGMCK/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 13-12-24 P19 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JOSÉ FRANCISCO COELHO CORREIA',N'CODÓ',NULL,N'3.459.419 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-002-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-002.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-002. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-003: https://drive.google.com/file/d/1_oxmqgctcVfao4U6dYKOaNy_XeGMO3nV/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1_oxmqgctcVfao4U6dYKOaNy_XeGMO3nV') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-003.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1_oxmqgctcVfao4U6dYKOaNy_XeGMO3nV';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-12-24 P5 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-12-05T04:30:00',126),N'Finalizado',N'309/2024',N'P5',N'ETL:SOE II:DRIVE:1_oxmqgctcVfao4U6dYKOaNy_XeGMO3nV',N'QUADRA 01, CONJUNTO 10 (número da casa/lote não identificada) SETOR NORTE,
ESTRUTURAL/DF
(Coordenada Geográficas: -15.779780, -47.997122)',N'QUADRA 01, CONJUNTO 10 (número da casa/lote não identificada) SETOR NORTE,
ESTRUTURAL/DF
• 
• (Coordenada Geográficas: -15.779780, -47.997122)',N'https://maps.app.goo.gl/H6BPsCVJY7JqDfwY8',-15.7797730,-47.9971380,N'Importação histórica: SOEII-003. Origem: https://drive.google.com/file/d/1_oxmqgctcVfao4U6dYKOaNy_XeGMO3nV/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-12-24 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JUSSARA JOULLIE DE AGUIAR',NULL,NULL,N'8390005 SSP/PE',CONVERT(datetime,N'1992-02-06',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-003-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-003.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-003. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-004: https://drive.google.com/file/d/1CMNnBzZzbZB5696g6mpF-EZIK6keXxFx/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1CMNnBzZzbZB5696g6mpF-EZIK6keXxFx') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-004.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1CMNnBzZzbZB5696g6mpF-EZIK6keXxFx';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-11-24 P31 - SOE II - ',0,1,NULL,CONVERT(datetime,N'2024-11-19T05:00:00',126),N'Finalizado',N'000',N'P31',N'ETL:SOE II:DRIVE:1CMNnBzZzbZB5696g6mpF-EZIK6keXxFx',N'Invasão Próxima à Unidade de Internação.',N'Invasão Próxima à Unidade de Internação.',N'https://maps.app.goo.gl/T7K7yWAHxp4cD17K7',-15.6375960,-47.6628920,N'Importação histórica: SOEII-004. Origem: https://drive.google.com/file/d/1CMNnBzZzbZB5696g6mpF-EZIK6keXxFx/view
Ressalva da conferência: Há referência a comparsa sem nome; confirmar quantidade de alvos.
Ressalva da conferência: OS divergente/ausente: conteúdo 000; planilha 000/2024.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-11-24 P31 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JEFERSON FIRMINO DE MORAIS',N'Mexicano',NULL,N'3049902 SSP/DF',CONVERT(datetime,N'1995-06-30',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-004-1',N'FiliacaoTexto: ARTEMIZA FIRMINO ROSA e JOSE CARLOS RODRIGUES DE MORAIS');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-004.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-004. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-005: https://drive.google.com/file/d/13VQvhCv3pCewQ2uJLfZQCq94uUQzJ0-T/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:13VQvhCv3pCewQ2uJLfZQCq94uUQzJ0-T') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-005.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:13VQvhCv3pCewQ2uJLfZQCq94uUQzJ0-T';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 13-11-24 P5 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-11-13T04:30:00',126),N'Finalizado',N'292/2024',N'P5',N'ETL:SOE II:DRIVE:13VQvhCv3pCewQ2uJLfZQCq94uUQzJ0-T',N'QNM 7 CONJUNTO G CASA 32 – CEILÂNDIA/DF',N'QNM 7 CONJUNTO G CASA 32 – CEILÂNDIA/DF
•',N'https://maps.app.goo.gl/Y3oFEgLxkcCZhyFn7',-15.8320720,-48.0991650,N'Importação histórica: SOEII-005. Origem: https://drive.google.com/file/d/13VQvhCv3pCewQ2uJLfZQCq94uUQzJ0-T/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 13-11-24 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06398218124') > 1 THROW 51000, 'CPF duplicado: SOEII-005. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06398218124';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ÍTALO LAGO LEMOS LOPES',NULL,N'06398218124',N'3582527 SSP/DF',CONVERT(datetime,N'1998-12-28',126),N'Itamara Lemos Lopes',N'José Lopes da Silva',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ÍTALO LAGO LEMOS LOPES',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3582527 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1998-12-28',126),DataNascimento),NomeMae=COALESCE(N'Itamara Lemos Lopes',NomeMae),NomePai=COALESCE(N'José Lopes da Silva',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-005-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-005.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-005. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-006: https://drive.google.com/file/d/1uhFXJIeZomiM7Kk_8socPkiCTO1A-y78/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1uhFXJIeZomiM7Kk_8socPkiCTO1A-y78') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-006.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1uhFXJIeZomiM7Kk_8socPkiCTO1A-y78';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 07-11-24 CORPATRI - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-11-07T05:30:00',126),N'Finalizado',N'287/2024',N'CORPATRI',N'ETL:SOE II:DRIVE:1uhFXJIeZomiM7Kk_8socPkiCTO1A-y78',N'SHSN CHÁCARA CARNEIRO 17A, LOTE 18 (PRÓXIMO À EQNP 8/12) - SOL NASCENTE -
CEILÂNDIA/DF',N'SHSN CHÁCARA CARNEIRO 17A, LOTE 18 (PRÓXIMO À EQNP 8/12) - SOL NASCENTE -
CEILÂNDIA/DF
➢',N'https://maps.app.goo.gl/MVXUDJSBx1oFaLyGA',-15.8346540,-48.1219180,N'Importação histórica: SOEII-006. Origem: https://drive.google.com/file/d/1uhFXJIeZomiM7Kk_8socPkiCTO1A-y78/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 07-11-24 CORPATRI - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04450766156') > 1 THROW 51000, 'CPF duplicado: SOEII-006. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04450766156';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GEORGE EDUARDO DA SILVA DE SOUSA',N'DÚ',N'04450766156',N'3.097.264 SSP/DF',CONVERT(datetime,N'1994-02-17',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'GEORGE EDUARDO DA SILVA DE SOUSA',Nome),Alcunha=COALESCE(N'DÚ',Alcunha),RG=COALESCE(N'3.097.264 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1994-02-17',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-006-1',N'FiliacaoTexto: Antonio Fernando Nunes de Sousa e de Helena Aparecida da Silva de Sousa');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-006.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-006. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-007: https://drive.google.com/file/d/1u9dMyRMMclAibc4TSwkyXaDg1zhP5Qy3/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1u9dMyRMMclAibc4TSwkyXaDg1zhP5Qy3') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-007.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1u9dMyRMMclAibc4TSwkyXaDg1zhP5Qy3';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-10-24 P12 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-10-30T05:50:00',126),N'Finalizado',N'278/2024',N'P12',N'ETL:SOE II:DRIVE:1u9dMyRMMclAibc4TSwkyXaDg1zhP5Qy3',N'QNM 23, COJUNTO M, LOTE 18 - Ceilândia/DF',N'QNM 23, COJUNTO M, LOTE 18 - Ceilândia/DF
➢',N'https://maps.app.goo.gl/bANDDgS5PsWYJGZdA',-15.8297309,-48.0922921,N'Importação histórica: SOEII-007. Origem: https://drive.google.com/file/d/1u9dMyRMMclAibc4TSwkyXaDg1zhP5Qy3/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-10-24 P12 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'FÁBIO DA SILVA SOUSA',NULL,NULL,N'2835871 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-007-1',N'FiliacaoTexto: FRANCISCA DA SILVA SOUSA e FRANCISCO DAS CHAGAS CARDOSO SOUSA');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-007.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-007. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-008: https://drive.google.com/file/d/1RCFZgsjjWV-__NPBZTzZuHzV0_Np_WvY/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1RCFZgsjjWV-__NPBZTzZuHzV0_Np_WvY') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-008.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1RCFZgsjjWV-__NPBZTzZuHzV0_Np_WvY';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 22-10-24 CORPATRI - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-10-22T06:00:00',126),N'Finalizado',N'275/2024',N'CORPATRI',N'ETL:SOE II:DRIVE:1RCFZgsjjWV-__NPBZTzZuHzV0_Np_WvY',N'QSC 19 Chácara 28-A Quadra 09 Lote 12, Setor Primavera, Taguatinga/DF',N'QSC 19 Chácara 28-A Quadra 09 Lote 12, Setor Primavera, Taguatinga/DF
•',N'https://maps.app.goo.gl/9NJtYHE4K1Qb2Kpy7',-15.8443640,-48.0696890,N'Importação histórica: SOEII-008. Origem: https://drive.google.com/file/d/1RCFZgsjjWV-__NPBZTzZuHzV0_Np_WvY/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 22-10-24 CORPATRI - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'31684114187') > 1 THROW 51000, 'CPF duplicado: SOEII-008. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'31684114187';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MILTON DE ASSIS MACHADO',NULL,N'31684114187',N'809.175 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'MILTON DE ASSIS MACHADO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'809.175 SSP/DF',RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-008-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-008.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-008. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-009: https://drive.google.com/file/d/197_2Pyop_gKl0nFdmbiur6rwc8QLNFX6/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:197_2Pyop_gKl0nFdmbiur6rwc8QLNFX6') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-009.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:197_2Pyop_gKl0nFdmbiur6rwc8QLNFX6';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 14-10-24 P13 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-10-14T05:00:00',126),N'Finalizado',N'269/2024',N'P13',N'ETL:SOE II:DRIVE:197_2Pyop_gKl0nFdmbiur6rwc8QLNFX6',N'QMS 51-A, Modulo C, Lote 03, Apartamento 01 - Sobradinho II/DF',N'QMS 51-A, Modulo C, Lote 03, Apartamento 01 - Sobradinho II/DF
•',N'https://maps.app.goo.gl/6L4Y4y2ESdsBkwY19',-15.6323880,-47.8293270,N'Importação histórica: SOEII-009. Origem: https://drive.google.com/file/d/197_2Pyop_gKl0nFdmbiur6rwc8QLNFX6/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 14-10-24 P13 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'SAMUEL VALADARES VIANA MOREIRA',NULL,NULL,N'3071188 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-009-1',N'FiliacaoTexto: Eurídice Valquíria Valadares Viana e Walter Rodrigues Moreira');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-009.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-009. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-010: https://drive.google.com/file/d/1D8ju5-A1PksiOfMdTwizjo0hXFqyS5OX/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1D8ju5-A1PksiOfMdTwizjo0hXFqyS5OX') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-010.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1D8ju5-A1PksiOfMdTwizjo0hXFqyS5OX';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 10-10-24 P5 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-10-10T04:30:00',126),N'Finalizado',N'267/2024',N'P5',N'ETL:SOE II:DRIVE:1D8ju5-A1PksiOfMdTwizjo0hXFqyS5OX',N'QR 410 CJ 20 LT 20 SAMAMBAIA NORTE',N'QR 410 CJ 20 LT 20 SAMAMBAIA NORTE
•',N'https://maps.app.goo.gl/WyxY42ehUnZDNTmz7',-15.8581400,-48.0780540,N'Importação histórica: SOEII-010. Origem: https://drive.google.com/file/d/1D8ju5-A1PksiOfMdTwizjo0hXFqyS5OX/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 10-10-24 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'THIAGO VIEIRA GOMES',N'THIAGO INDIO',NULL,N'2684941 SSP/DF',NULL,N'Rosely Vieira Gomes',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-010-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-010.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-010. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-011: https://drive.google.com/file/d/1mdrywnVBY6xoVYRdElcyfN7kGgB44Prd/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1mdrywnVBY6xoVYRdElcyfN7kGgB44Prd') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-011.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1mdrywnVBY6xoVYRdElcyfN7kGgB44Prd';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 09-10-24 P11 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-10-09T05:00:00',126),N'Finalizado',N'266/2024',N'P11',N'ETL:SOE II:DRIVE:1mdrywnVBY6xoVYRdElcyfN7kGgB44Prd',N'SHA CONJUNTO 05 CHÁCARA 140 B (PENÚLTIMA CASA) – ARNIQUEIRAS/DF',N'SHA CONJUNTO 05 CHÁCARA 140 B (PENÚLTIMA CASA) – ARNIQUEIRAS/DF',N'https://maps.app.goo.gl/hf9TPoEkX2dGrotQ8',-15.8619970,-48.0140240,N'Importação histórica: SOEII-011. Origem: https://drive.google.com/file/d/1mdrywnVBY6xoVYRdElcyfN7kGgB44Prd/view
Ressalva da conferência: Seção de identificação não segmentada: conferir texto integral.
Ressalva da conferência: Nome transcrito não localizado automaticamente: HELBERT DA COSTA ALVES
Ressalva da conferência: Nome transcrito não localizado automaticamente: VINICIUS FERREIRA DIAS',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 09-10-24 P11 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'HELBERT DA COSTA ALVES',NULL,NULL,N'3502562 SSP/DF',NULL,N'Maria Aparecida Vitorino da Costa',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-011-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-011.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-011. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-012: https://drive.google.com/file/d/1r5gRGS6UDgC9SNi1Udoi0iGSLDtBzYKv/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1r5gRGS6UDgC9SNi1Udoi0iGSLDtBzYKv') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-012.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1r5gRGS6UDgC9SNi1Udoi0iGSLDtBzYKv';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 24-09-24 P14 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-09-24T05:00:00',126),N'Finalizado',N'250/2024',N'P14',N'ETL:SOE II:DRIVE:1r5gRGS6UDgC9SNi1Udoi0iGSLDtBzYKv',N'SH RIBEIRAO/COND PORTO RICO, 3ª ETAPA QUADRA 19A LOTE 52 - SANTA MARIA/DF
[',N'SH RIBEIRAO/COND PORTO RICO, 3ª ETAPA QUADRA 19A LOTE 52 - SANTA MARIA/DF
• 
[',N'https://maps.app.goo.gl/XtvTMDjE713DZP9h8',-16.0371530,-48.0190430,N'Importação histórica: SOEII-012. Origem: https://drive.google.com/file/d/1r5gRGS6UDgC9SNi1Udoi0iGSLDtBzYKv/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 24-09-24 P14 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ERIBERTO AMARO DOS SANTOS JÚNIOR',NULL,NULL,N'3.436.464 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-012-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-012.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-012. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-013: https://drive.google.com/file/d/14ZBxlrbnACMd8-xqWMBF6bLxWK-9McWD/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:14ZBxlrbnACMd8-xqWMBF6bLxWK-9McWD') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-013.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:14ZBxlrbnACMd8-xqWMBF6bLxWK-9McWD';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 20-09-24 P15 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-09-20T05:30:00',126),N'Finalizado',N'249/2024',N'P15',N'ETL:SOE II:DRIVE:14ZBxlrbnACMd8-xqWMBF6bLxWK-9McWD',N'QNN 03 CONJUNTO I CASA 47',N'QNN 03 CONJUNTO I CASA 47
•',N'https://maps.app.goo.gl/HUYX15LWJZ89Pnfr7',-15.8174560,-48.1121570,N'Importação histórica: SOEII-013. Origem: https://drive.google.com/file/d/14ZBxlrbnACMd8-xqWMBF6bLxWK-9McWD/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 20-09-24 P15 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PEDRO HENRIQUE DE OLIVEIRA SOUZA',NULL,NULL,N'4.258.149 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-013-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MAGNUM BRITO DE OLIVEIRA ADORNELAS',NULL,NULL,N'2.775.387 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-013-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-013.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-013. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-014: https://drive.google.com/file/d/1h8PkR4BAPqZfuDvw-se3wMkRZbZIkDme/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1h8PkR4BAPqZfuDvw-se3wMkRZbZIkDme') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-014.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1h8PkR4BAPqZfuDvw-se3wMkRZbZIkDme';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 23-08-24 P26 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-08-23T05:00:00',126),N'Finalizado',N'226/2024',N'P26',N'ETL:SOE II:DRIVE:1h8PkR4BAPqZfuDvw-se3wMkRZbZIkDme',N'QSC 19 CHÁCARA 25 CONJUNTO A1 S/N – TAGUATINGA/DF',N'QSC 19 CHÁCARA 25 CONJUNTO A1 S/N – TAGUATINGA/DF
•',N'https://maps.app.goo.gl/5a4xrG1w2B7CTUaY8',-15.8469930,-48.0597240,N'Importação histórica: SOEII-014. Origem: https://drive.google.com/file/d/1h8PkR4BAPqZfuDvw-se3wMkRZbZIkDme/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 23-08-24 P26 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GUILHERME VINÍCIUS DA SILVA SALIM',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-014-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-014.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-014. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-015: https://drive.google.com/file/d/1AlNWvNbTVkoFSZ6hjex0UA97QO_zbris/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1AlNWvNbTVkoFSZ6hjex0UA97QO_zbris') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-015.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1AlNWvNbTVkoFSZ6hjex0UA97QO_zbris';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-08-24 CHPP - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-08-15T04:30:00',126),N'Finalizado',N'221/2024',N'CHPP',N'ETL:SOE II:DRIVE:1AlNWvNbTVkoFSZ6hjex0UA97QO_zbris',N'COLÔNIA AGRÍCOLA RIACHO FUNDO I, CHÁCARA 23, LOTE 21, RIACHO FUNDO',N'COLÔNIA AGRÍCOLA RIACHO FUNDO I, CHÁCARA 23, LOTE 21, RIACHO FUNDO',N'https://maps.app.goo.gl/7ecccBt6KWUHqt6M7',-15.8787080,-47.9868440,N'Importação histórica: SOEII-015. Origem: https://drive.google.com/file/d/1AlNWvNbTVkoFSZ6hjex0UA97QO_zbris/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-08-24 CHPP - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'LEONARDO CÔPO LIMA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-015-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-015.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-015. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-016: https://drive.google.com/file/d/1U1hSgQX_7vktTWOyxbE-H9upI_ThA4DQ/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1U1hSgQX_7vktTWOyxbE-H9upI_ThA4DQ') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-016.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1U1hSgQX_7vktTWOyxbE-H9upI_ThA4DQ';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 14-08-24 P2 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-08-14T08:00:00',126),N'Finalizado',N'220/2024',N'P2',N'ETL:SOE II:DRIVE:1U1hSgQX_7vktTWOyxbE-H9upI_ThA4DQ',N'Banca PH IMPORTS – Feira dos Importados – A-238/A-240; Banca PH IMPORTS – Feira dos Importados – A-26',N'Banca PH IMPORTS – Feira dos Importados – A-238/A-240; Banca PH IMPORTS – Feira dos Importados – A-26',N'https://maps.app.goo.gl/2cUnNSzAhBhUM2mUA',-15.7971308,-47.9504640,N'Importação histórica: SOEII-016. Origem: https://drive.google.com/file/d/1U1hSgQX_7vktTWOyxbE-H9upI_ThA4DQ/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 14-08-24 P2 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PEDRO HENRIQUE BARBOSA FELIX',NULL,NULL,N'3142693 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-016-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-016.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-016. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-017: https://drive.google.com/file/d/1zrlnkcYF7vhWdHP6cUM3elEGhzufiq_m/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1zrlnkcYF7vhWdHP6cUM3elEGhzufiq_m') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-017.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1zrlnkcYF7vhWdHP6cUM3elEGhzufiq_m';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-08-24 P11 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-08-08T05:30:00',126),N'Finalizado',N'214/2024',N'P11',N'ETL:SOE II:DRIVE:1zrlnkcYF7vhWdHP6cUM3elEGhzufiq_m',N'QR 1-A, chácara 43/45, Rua do Sossego, Candangolândia/DF (Kátia):
. Rua do Sossego, chácara 46/47, Candangolândia/DF (Thiago):',N'QR 1-A, chácara 43/45, Rua do Sossego, Candangolândia/DF (Kátia):

• . Rua do Sossego, chácara 46/47, Candangolândia/DF (Thiago):',N'https://maps.app.goo.gl/CntofkwTpZpbvNgb7',-15.8621170,-47.9559580,N'Importação histórica: SOEII-017. Origem: https://drive.google.com/file/d/1zrlnkcYF7vhWdHP6cUM3elEGhzufiq_m/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-08-24 P11 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'KÁTIA LORENA DE ALBUQUERQUE',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-017-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'THIAGO RODRIGUES BEZERRA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-017-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-017.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-017. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-018: https://drive.google.com/file/d/1R7HxPqEPW_yuBFHk6RzCsLASZk_dPggM/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1R7HxPqEPW_yuBFHk6RzCsLASZk_dPggM') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-018.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1R7HxPqEPW_yuBFHk6RzCsLASZk_dPggM';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-07-24 CORF - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-07-30T04:30:00',126),N'Finalizado',N'197/2024',N'CORF',N'ETL:SOE II:DRIVE:1R7HxPqEPW_yuBFHk6RzCsLASZk_dPggM',N'QNN 05, CONJUNTO K, CASA 13 – CEILÂNDIA/DF
ANTECEDENTES:
HOMICÍDIO-2010*; TRÁFICO-2011*; ROUBO-201',N'QNN 05, CONJUNTO K, CASA 13 – CEILÂNDIA/DF
• 
• ANTECEDENTES:
➢ HOMICÍDIO-2010*; TRÁFICO-2011*; ROUBO-201',N'https://maps.app.goo.gl/HLQTnhxTyDE56ies8',-15.8113103,-48.1163620,N'Importação histórica: SOEII-018. Origem: https://drive.google.com/file/d/1R7HxPqEPW_yuBFHk6RzCsLASZk_dPggM/view
Ressalva da conferência: Nome ADELICE PEREIRA DE SIQUEIRA CHAGAS sem rótulo: confirmar vínculo, não tratado como segundo alvo.
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.
Ressalva da conferência: O ponto do link indica St. N QNN 5 nº 5, mas o texto informa Conjunto K, Casa 13. A API retornou centro genérico de QNN 5, descartado. Confirmar o link do imóvel.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-07-24 CORF - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'WELLINGTON SIQUEIRA DAS CHAGAS',NULL,NULL,N'3380592/SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-018-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-018.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-018. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-019: https://drive.google.com/file/d/1dpuTt2GCuNMcrbNgZ8kPL-2ht41WhK7N/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1dpuTt2GCuNMcrbNgZ8kPL-2ht41WhK7N') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-019.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1dpuTt2GCuNMcrbNgZ8kPL-2ht41WhK7N';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-07-24 DRCC - SOE II - ',0,0,NULL,CONVERT(datetime,N'2024-07-26T04:45:00',126),N'Finalizado',N'194/2024',N'DRCC',N'ETL:SOE II:DRIVE:1dpuTt2GCuNMcrbNgZ8kPL-2ht41WhK7N',N'Quadra 32, Lote 96, Casa 4, Setor Oeste, Gama, Brasília/DF',N'Quadra 32, Lote 96, Casa 4, Setor Oeste, Gama, Brasília/DF
•',N'https://maps.app.goo.gl/2rGfUrRiDk54Da597',-16.0199430,-48.0767930,N'Importação histórica: SOEII-019. Origem: https://drive.google.com/file/d/1dpuTt2GCuNMcrbNgZ8kPL-2ht41WhK7N/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-07-24 DRCC - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'KATHYUCIA COSTA SANTOS',NULL,NULL,N'3.204.808/SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-019-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-019.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-019. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-020: https://drive.google.com/file/d/1UIOMis5HTk-n9L_iVm77Gs3JX8-_OiSS/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1UIOMis5HTk-n9L_iVm77Gs3JX8-_OiSS') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-020.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1UIOMis5HTk-n9L_iVm77Gs3JX8-_OiSS';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 18-07-24 P9 - SOE II - ',0,0,NULL,CONVERT(datetime,N'2024-07-18T05:20:00',126),N'Finalizado',N'188/2024',N'P9',N'ETL:SOE II:DRIVE:1UIOMis5HTk-n9L_iVm77Gs3JX8-_OiSS',N'Qd 05 conj L bloco D apto 202 – varjão',N'Qd 05 conj L bloco D apto 202 – varjão
•',N'https://maps.app.goo.gl/uDiSsYfgjUQgmTXW8',-15.7082280,-47.8732840,N'Importação histórica: SOEII-020. Origem: https://drive.google.com/file/d/1UIOMis5HTk-n9L_iVm77Gs3JX8-_OiSS/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 18-07-24 P9 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'NEY LUCAS NUNES DE SOUSA SILVA',NULL,NULL,N'3810138/SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-020-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-020.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-020. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-021: https://drive.google.com/file/d/1o4VgjyqVzWK7BN3tJy3kXAYbrG-VU8dt/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1o4VgjyqVzWK7BN3tJy3kXAYbrG-VU8dt') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-021.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1o4VgjyqVzWK7BN3tJy3kXAYbrG-VU8dt';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-07-24 P29 - SOE II - ',0,0,NULL,CONVERT(datetime,N'2024-07-05T04:45:00',126),N'Finalizado',N'176/2024',N'P29',N'ETL:SOE II:DRIVE:1o4VgjyqVzWK7BN3tJy3kXAYbrG-VU8dt',N'QD. 01, Conjunto J, Casa 21A, Apt 101, Planaltina/DF',N'QD. 01, Conjunto J, Casa 21A, Apt 101, Planaltina/DF
•',N'https://maps.app.goo.gl/aqMZo3MTtPGdxkqv8',-15.6434740,-47.6433530,N'Importação histórica: SOEII-021. Origem: https://drive.google.com/file/d/1o4VgjyqVzWK7BN3tJy3kXAYbrG-VU8dt/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-07-24 P29 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07711959150') > 1 THROW 51000, 'CPF duplicado: SOEII-021. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07711959150';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Rafael Carvalho da Silva',NULL,N'07711959150',NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Rafael Carvalho da Silva',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-021-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-021.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-021. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-022: https://drive.google.com/file/d/1o7uThCmoMPwWaNF3GJLPRshZz79QmHQ4/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1o7uThCmoMPwWaNF3GJLPRshZz79QmHQ4') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-022.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1o7uThCmoMPwWaNF3GJLPRshZz79QmHQ4';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-06-24 P14 - SOE II - ',0,0,NULL,CONVERT(datetime,N'2024-06-28T05:00:00',126),N'Finalizado',N'163/2024',N'P14',N'ETL:SOE II:DRIVE:1o7uThCmoMPwWaNF3GJLPRshZz79QmHQ4',N'QD. 11, Conjunto E, Casa 08, Setor Sul, Gama/DF',N'QD. 11, Conjunto E, Casa 08, Setor Sul, Gama/DF',N'https://maps.app.goo.gl/hgtLJxs41hfAGvVi9',-16.0352200,-48.0642190,N'Importação histórica: SOEII-022. Origem: https://drive.google.com/file/d/1o7uThCmoMPwWaNF3GJLPRshZz79QmHQ4/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-06-24 P14 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Priscila Vieira da Mota',NULL,NULL,N'2.438.302/SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-022-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-022.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-022. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-023: https://drive.google.com/file/d/1ElIcbCp2XRQeZSYPlGXJIQDFD9xYIseS/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ElIcbCp2XRQeZSYPlGXJIQDFD9xYIseS') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-023.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ElIcbCp2XRQeZSYPlGXJIQDFD9xYIseS';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 12-06-24 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-06-12T20:00:00',126),N'Finalizado',N'143/2024',N'P8',N'ETL:SOE II:DRIVE:1ElIcbCp2XRQeZSYPlGXJIQDFD9xYIseS',N'QUADRA 4, CONJUNTO 8, CASA 14, SETOR NORTE, ESTRUTURAL/DF',N'QUADRA 4, CONJUNTO 8, CASA 14, SETOR NORTE, ESTRUTURAL/DF',N'https://maps.app.goo.gl/oDYQMR6DwbaNumEU6',-15.7788990,-47.9908870,N'Importação histórica: SOEII-023. Origem: https://drive.google.com/file/d/1ElIcbCp2XRQeZSYPlGXJIQDFD9xYIseS/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 12-06-24 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JEREMIAS BARBOSA DA SILVA',N'JEREBA',NULL,N'4364530 SSP/DF',CONVERT(datetime,N'2003-03-05',126),N'SARA ALVES BARBOSA',N'PAULO DA SILVA',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-023-1',N'Naturalidade: Corrente /PI
Sexo: Masculino');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-023.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-023. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-024: https://drive.google.com/file/d/16aNwfAQQPRE_nWWvP9hbNBltMz3w51yd/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:16aNwfAQQPRE_nWWvP9hbNBltMz3w51yd') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-024.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:16aNwfAQQPRE_nWWvP9hbNBltMz3w51yd';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 07-05-24 P18 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-05-07T05:10:00',126),N'Finalizado',N'119/2024',N'P18',N'ETL:SOE II:DRIVE:16aNwfAQQPRE_nWWvP9hbNBltMz3w51yd',N'QUADRA 401, CONJUNTO B, CASA 26, POR DO SOL – CEILÂNDIA',N'QUADRA 401, CONJUNTO B, CASA 26, POR DO SOL – CEILÂNDIA',N'https://maps.app.goo.gl/UumwR9SMvKUkA89h7',-15.8561840,-48.1197620,N'Importação histórica: SOEII-024. Origem: https://drive.google.com/file/d/16aNwfAQQPRE_nWWvP9hbNBltMz3w51yd/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 07-05-24 P18 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'EDILSON CORDEIRO RODRIGUES',NULL,NULL,N'557517 SSP/DF',CONVERT(datetime,N'1962-01-06',126),N'CIRENE DE OLIVEIRA RODRIGUES',N'LORIVAL CORDEIRO DE OLIVEIRA',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-024-1',N'Naturalidade: BRASÍLIA / DF
Nacionalidade: BRASILEIRA
Sexo: Masculino');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-024.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-024. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-025: https://drive.google.com/file/d/1jb4IAh4G3wzp3by_LMUgPjWThCe2eciV/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1jb4IAh4G3wzp3by_LMUgPjWThCe2eciV') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-025.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1jb4IAh4G3wzp3by_LMUgPjWThCe2eciV';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 03-05-24 P12 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-05-03T19:00:00',126),N'Finalizado',N'115/2024',N'P12',N'ETL:SOE II:DRIVE:1jb4IAh4G3wzp3by_LMUgPjWThCe2eciV',N'SHSN - CHACARA 06 CONJUNTO B LOTE 13',N'SHSN - CHACARA 06 CONJUNTO B LOTE 13',N'https://maps.app.goo.gl/S7dHBedsgpCtgU1V6',-15.8249672,-48.1568281,N'Importação histórica: SOEII-025. Origem: https://drive.google.com/file/d/1jb4IAh4G3wzp3by_LMUgPjWThCe2eciV/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 03-05-24 P12 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04709386170') > 1 THROW 51000, 'CPF duplicado: SOEII-025. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04709386170';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RAQUEL PEREIRA DA SILVA',NULL,N'04709386170',N'3017649',CONVERT(datetime,N'1993-07-29',126),N'Debora Pereira da SILVA',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RAQUEL PEREIRA DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3017649',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1993-07-29',126),DataNascimento),NomeMae=COALESCE(N'Debora Pereira da SILVA',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-025-1',NULL);
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05265972161') > 1 THROW 51000, 'CPF duplicado: SOEII-025. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05265972161';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Johne De sousa Lima',NULL,N'05265972161',N'3237551',CONVERT(datetime,N'1997-02-10',126),N'Maria Lima da Rocha de sousa',N'Joao de Sousa Lima',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Johne De sousa Lima',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3237551',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1997-02-10',126),DataNascimento),NomeMae=COALESCE(N'Maria Lima da Rocha de sousa',NomeMae),NomePai=COALESCE(N'Joao de Sousa Lima',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-025-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-025.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-025. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-026: https://drive.google.com/file/d/1usHsGYbpSwVhgkE9Klp_Vau6udK8J3w7/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1usHsGYbpSwVhgkE9Klp_Vau6udK8J3w7') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-026.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1usHsGYbpSwVhgkE9Klp_Vau6udK8J3w7';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 25-04-24 P23 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-04-25T04:10:00',126),N'Finalizado',N'107/2024',N'P23',N'ETL:SOE II:DRIVE:1usHsGYbpSwVhgkE9Klp_Vau6udK8J3w7',N'SHSN, Chácara 26, Lote 09, Sol Nascente- DF',N'SHSN, Chácara 150, Quadra 01, Conjunto Q, Sol Nascente – DF',N'https://maps.app.goo.gl/ZWpGoD9sjJ38tFMYA',-15.8295323,-48.1224771,N'Importação histórica: SOEII-026. Origem: https://drive.google.com/file/d/1usHsGYbpSwVhgkE9Klp_Vau6udK8J3w7/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 25-04-24 P23 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PEDRO JONAS MELO ALBUQUERQUE NASCIMENTO',NULL,NULL,NULL,CONVERT(datetime,N'2005-03-07',126),N'MICHELINE MELO DE ALBUQUERQUE BRAGA DO NASCIMENTO',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-026-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-026.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-026. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-027: https://drive.google.com/file/d/1s7nvJndbrO8PMyUqB_2mwuMWLCX1-81Q/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1s7nvJndbrO8PMyUqB_2mwuMWLCX1-81Q') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-027.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1s7nvJndbrO8PMyUqB_2mwuMWLCX1-81Q';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 22-03-24 P20 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-03-22T04:40:00',126),N'Finalizado',N'067/2024',N'P20',N'ETL:SOE II:DRIVE:1s7nvJndbrO8PMyUqB_2mwuMWLCX1-81Q',N'Conjunto Q, Casa 11, Condomínio Residencial Paraíso, Setor Oeste, Gama/DF',N'Conjunto Q, Casa 11, Condomínio Residencial Paraíso, Setor Oeste, Gama/DF',N'https://maps.app.goo.gl/CTJpiFvCrJNBUAGbA',-15.9988030,-48.0690450,N'Importação histórica: SOEII-027. Origem: https://drive.google.com/file/d/1s7nvJndbrO8PMyUqB_2mwuMWLCX1-81Q/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 22-03-24 P20 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GERSON BRENDO MOREIRA FERREIRA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-027-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-027.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-027. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-028: https://drive.google.com/file/d/1mVhdEyBtg_R3QJ7E5zhLaLVf0AasKiIV/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1mVhdEyBtg_R3QJ7E5zhLaLVf0AasKiIV') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-028.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1mVhdEyBtg_R3QJ7E5zhLaLVf0AasKiIV';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 12-03-24 P6 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2024-03-12T04:10:00',126),N'Finalizado',N'055/2024',N'P6',N'ETL:SOE II:DRIVE:1mVhdEyBtg_R3QJ7E5zhLaLVf0AasKiIV',N'1) Quadra 32, Casa 23, Condomínio Ouro Verde, Vendinha, Monte Alto, Padre Bernardo/GO; DOE 1
2) Rodovia DF 250 KM 3/5 lote 18 – Sobradinho dos Melos – Paranoá/DF; DOE 2 (SOE II)
3) Quadra 20, Conjunto G, casa 23 – Paranoá/DF; P06
4) Quadra 30, casas 29 – Del Lago – Itapuã/DF; P06
5) Quadra 18, Conjunto P, casa 38 – Paranoá/DF; P06
6) Quadra 20, Conjunto B, casa 27 – Paranoá/DF. P0',N'1) Quadra 32, Casa 23, Condomínio Ouro Verde, Vendinha, Monte Alto, Padre Bernardo/GO; DOE 1
2) Rodovia DF 250 KM 3/5 lote 18 – Sobradinho dos Melos – Paranoá/DF; DOE 2 (SOE II)
3) Quadra 20, Conjunto G, casa 23 – Paranoá/DF; P06
4) Quadra 30, casas 29 – Del Lago – Itapuã/DF; P06
5) Quadra 18, Conjunto P, casa 38 – Paranoá/DF; P06
6) Quadra 20, Conjunto B, casa 27 – Paranoá/DF. P0',N'https://maps.app.goo.gl/aMdAC1H7tCW8g96N8',-15.7928889,-47.7008333,N'Importação histórica: SOEII-028. Origem: https://drive.google.com/file/d/1mVhdEyBtg_R3QJ7E5zhLaLVf0AasKiIV/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 12-03-24 P6 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GUILHERME MARTINS DA SILVA',NULL,NULL,N'3096789 - SSP/DF',CONVERT(datetime,N'1994-10-12',126),N'RISOMAR MARTINS DO NASCIMENTO',N'DJALMA JOSE DA SILVA RG: 3096789 - SSP/DF',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-028-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-028.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-028. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-029: https://drive.google.com/file/d/1lfvl6Ojhb3I05K-wK4VUgy6VIINB3i1_/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1lfvl6Ojhb3I05K-wK4VUgy6VIINB3i1_') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-029.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1lfvl6Ojhb3I05K-wK4VUgy6VIINB3i1_';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-03-24 P29 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-03-08T05:00:00',126),N'Finalizado',N'055/2024',N'P29',N'ETL:SOE II:DRIVE:1lfvl6Ojhb3I05K-wK4VUgy6VIINB3i1_',N'Quadra 605 Conjunto 20 Casa 03 – Recanto das Emas/DF.
(Conferir no mandado)',N'Quadra 605 Conjunto 20 Casa 03 – Recanto das Emas/DF.
(Conferir no mandado)',N'https://maps.app.goo.gl/6auT4BF8UTpuSfR46',-15.9175750,-48.0646910,N'Importação histórica: SOEII-029. Origem: https://drive.google.com/file/d/1lfvl6Ojhb3I05K-wK4VUgy6VIINB3i1_/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-03-24 P29 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Paulo Joel Lopes de Merello',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-029-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-029.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-029. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-030: https://drive.google.com/file/d/1pBbhLUP4G4Z2ZlcMXTiC2hv_YQrNERTx/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1pBbhLUP4G4Z2ZlcMXTiC2hv_YQrNERTx') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-030.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1pBbhLUP4G4Z2ZlcMXTiC2hv_YQrNERTx';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 09-02-24 P5 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2024-02-09T04:30:00',126),N'Finalizado',N'035/2024',N'P5',N'ETL:SOE II:DRIVE:1pBbhLUP4G4Z2ZlcMXTiC2hv_YQrNERTx',N'Quadra 29 Conjunto A Casa 41 - Paranoá/DF.
(Conferir no mandado)',N'Quadra 29 Conjunto A Casa 41 - Paranoá/DF.
(Conferir no mandado)',N'https://maps.app.goo.gl/dWsK4J778b1iPm6x9',-15.7645980,-47.7811510,N'Importação histórica: SOEII-030. Origem: https://drive.google.com/file/d/1pBbhLUP4G4Z2ZlcMXTiC2hv_YQrNERTx/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 09-02-24 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'José Fernando Teófilo da Silva Júnior',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-030-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-030.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-030. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-031: https://drive.google.com/file/d/1r20TTjBeqFXaWWuWLxaHLUUfi3za02Nc/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1r20TTjBeqFXaWWuWLxaHLUUfi3za02Nc') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-031.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1r20TTjBeqFXaWWuWLxaHLUUfi3za02Nc';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-12-25 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-12-08T05:30:00',126),N'Finalizado',N'254/2025',N'P8',N'ETL:SOE II:DRIVE:1r20TTjBeqFXaWWuWLxaHLUUfi3za02Nc',N'QUADRA 03, CONJUNTO 06, CASA 11, SETOR LESTE, ESTRUTURAL/DF',N'QUADRA 03, CONJUNTO 06, CASA 11, SETOR LESTE, ESTRUTURAL/DF
•',N'https://maps.app.goo.gl/5eygRwMKuZeqTiK38',-15.7806460,-47.9959930,N'Importação histórica: SOEII-031. Origem: https://drive.google.com/file/d/1r20TTjBeqFXaWWuWLxaHLUUfi3za02Nc/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-12-25 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RAFAEL DOS SANTOS BARBOSA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-031-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'FELIPE DOS SANTOS BARBOSA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-031-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-031.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-031. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-032: https://drive.google.com/file/d/1JEfyTO1TWnTZAxmfMR6rByjQJ6D5dEjO/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1JEfyTO1TWnTZAxmfMR6rByjQJ6D5dEjO') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-032.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1JEfyTO1TWnTZAxmfMR6rByjQJ6D5dEjO';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 04-12-25 DECOR - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-12-04T04:30:00',126),N'Finalizado',N'253/2025',N'DECOR',N'ETL:SOE II:DRIVE:1JEfyTO1TWnTZAxmfMR6rByjQJ6D5dEjO',N'QNP 17, Conjunto F, Casa 3 – Ceilândia – DF',N'QNP 17, Conjunto F, Casa 3 – Ceilândia – DF
•',N'https://maps.app.goo.gl/SZ7hKU9Jri7VyJiP9',-15.8048280,-48.1315370,N'Importação histórica: SOEII-032. Origem: https://drive.google.com/file/d/1JEfyTO1TWnTZAxmfMR6rByjQJ6D5dEjO/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 04-12-25 DECOR - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MARCOS VINÍCIUS DE OLIVEIRA CARDOSO',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-032-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-032.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-032. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-033: https://drive.google.com/file/d/1dvWByGTbF-fcNmbgFei9qo49IeC8uBtU/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1dvWByGTbF-fcNmbgFei9qo49IeC8uBtU') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-033.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1dvWByGTbF-fcNmbgFei9qo49IeC8uBtU';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-11-25 P33 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-11-26T04:45:00',126),N'Finalizado',N'246/2025',N'P33',N'ETL:SOE II:DRIVE:1dvWByGTbF-fcNmbgFei9qo49IeC8uBtU',N'QR 315, CONJUNTO O, CASA 03 – SANTA MARIA/DF',N'QR 315, CONJUNTO O, CASA 03 – SANTA MARIA/DF
•',N'https://maps.app.goo.gl/5mnp1UhKQnKFB5Fp8',-16.0100430,-47.9968340,N'Importação histórica: SOEII-033. Origem: https://drive.google.com/file/d/1dvWByGTbF-fcNmbgFei9qo49IeC8uBtU/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-11-25 P33 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DEIVID RIBEIRO DE MELO',NULL,NULL,N'2.562.968 SSP/DF',CONVERT(datetime,N'1987-10-21',126),N'Verilde dos Santos Ribeiro',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-033-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-033.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-033. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-034: https://drive.google.com/file/d/1FKCu4EBT4T7Feb1jTEKjQhDbAyng57kj/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1FKCu4EBT4T7Feb1jTEKjQhDbAyng57kj') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-034.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1FKCu4EBT4T7Feb1jTEKjQhDbAyng57kj';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 06-11-25 P18 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-11-06T04:30:00',126),N'Finalizado',N'234/2025',N'P18',N'ETL:SOE II:DRIVE:1FKCu4EBT4T7Feb1jTEKjQhDbAyng57kj',N'Quadra 2, Conjunto H, Lote 5, Gama/DF',N'Quadra 2, Conjunto H, Lote 5, Gama/DF
•',N'https://maps.app.goo.gl/A4NqsFafmNF56ex68',-16.0241120,-48.0753360,N'Importação histórica: SOEII-034. Origem: https://drive.google.com/file/d/1FKCu4EBT4T7Feb1jTEKjQhDbAyng57kj/view
Ressalva da conferência: Rótulo Mãe contém dois nomes; papéis parentais não separados automaticamente.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 06-11-25 P18 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01729998127') > 1 THROW 51000, 'CPF duplicado: SOEII-034. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01729998127';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ALDO HENRIQUE GOMES COSTA',NULL,N'01729998127',N'2.616.883 SSP/DF',CONVERT(datetime,N'1989-07-30',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ALDO HENRIQUE GOMES COSTA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.616.883 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1989-07-30',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-034-1',N'FiliacaoTexto: Doraci Gomes Trindade e Aldo José da Silva Costa');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-034.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-034. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-035: https://drive.google.com/file/d/1LFbhM2sqo-_Ya6uIvxAGmCgvAtWTY6vH/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1LFbhM2sqo-_Ya6uIvxAGmCgvAtWTY6vH') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-035.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1LFbhM2sqo-_Ya6uIvxAGmCgvAtWTY6vH';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 17-10-25 P14 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-10-17T05:30:00',126),N'Finalizado',N'212/2025',N'P14',N'ETL:SOE II:DRIVE:1LFbhM2sqo-_Ya6uIvxAGmCgvAtWTY6vH',N'QD 09, CONJUNTO I CASA 21 – SETOR SUL do GAMA/DF',N'QD 09, CONJUNTO I CASA 21 – SETOR SUL do GAMA/DF
•',N'https://maps.app.goo.gl/NzUZ9tdntk16kq1P8',-16.0344930,-48.0673050,N'Importação histórica: SOEII-035. Origem: https://drive.google.com/file/d/1LFbhM2sqo-_Ya6uIvxAGmCgvAtWTY6vH/view
Ressalva da conferência: Confirmar se MAICON, descrito como cônjuge na identificação, também integra os alvos.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 17-10-25 P14 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70424910179') > 1 THROW 51000, 'CPF duplicado: SOEII-035. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70424910179';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'VANESSA PARAGUASSU DOS SANTOS',NULL,N'70424910179',N'2558389 SSP/DF',CONVERT(datetime,N'1990-08-08',126),N'Valdirene Bispo dos Santos',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'VANESSA PARAGUASSU DOS SANTOS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2558389 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1990-08-08',126),DataNascimento),NomeMae=COALESCE(N'Valdirene Bispo dos Santos',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-035-1',N'NomeAlternativo: VANESSA RODRIGUES DOS SANTOS');
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MAICON ALVES PARAGUASSU DA SILVA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-035-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-035.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-035. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-036: https://drive.google.com/file/d/1zOyidzZ3M74A52JULrChz0ssTl-AHiTh/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1zOyidzZ3M74A52JULrChz0ssTl-AHiTh') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-036.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1zOyidzZ3M74A52JULrChz0ssTl-AHiTh';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-09-25 P31 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-09-19T05:30:00',126),N'Finalizado',N'191/2025',N'P31',N'ETL:SOE II:DRIVE:1zOyidzZ3M74A52JULrChz0ssTl-AHiTh',N'QNP 22 CONJUTO E CASA 21, SETOR P SUL, CEILÂNDIA/DF',N'QNP 22 CONJUTO E CASA 21, SETOR P SUL, CEILÂNDIA/DF
•',N'https://maps.app.goo.gl/8n46vDhnXRLWzJbq7',-15.8382040,-48.1259230,N'Importação histórica: SOEII-036. Origem: https://drive.google.com/file/d/1zOyidzZ3M74A52JULrChz0ssTl-AHiTh/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-09-25 P31 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06309506102') > 1 THROW 51000, 'CPF duplicado: SOEII-036. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06309506102';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PAULO CEZAR DE MORAIS JÚNIOR',NULL,N'06309506102',N'3451356 SSP/DF',CONVERT(datetime,N'1997-08-25',126),N'Nadia Maria Pereira de Morais',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'PAULO CEZAR DE MORAIS JÚNIOR',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3451356 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1997-08-25',126),DataNascimento),NomeMae=COALESCE(N'Nadia Maria Pereira de Morais',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-036-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-036.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-036. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-037: https://drive.google.com/file/d/1PyGJpsVHW5F-Z19izGTLg1ycqbngoU6m/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1PyGJpsVHW5F-Z19izGTLg1ycqbngoU6m') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-037.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1PyGJpsVHW5F-Z19izGTLg1ycqbngoU6m';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 11-09-25 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-09-11T05:00:00',126),N'Finalizado',N'184/2025',N'P8',N'ETL:SOE II:DRIVE:1PyGJpsVHW5F-Z19izGTLg1ycqbngoU6m',N'QUADRA 04, CONJUNTO 05, CASA 45 – SETOR LESTE – CIDADE ESTRUTURAL/DF',N'QUADRA 04, CONJUNTO 05, CASA 45 – SETOR LESTE – CIDADE ESTRUTURAL/DF
•',N'https://maps.app.goo.gl/FP2TGCPLCwV1CsyTA',-15.7835320,-47.9913680,N'Importação histórica: SOEII-037. Origem: https://drive.google.com/file/d/1PyGJpsVHW5F-Z19izGTLg1ycqbngoU6m/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 11-09-25 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'FRANCISCO ROBSON PEREIRA DA SILVA DUTRA',NULL,NULL,N'2716522 SSP/DF',CONVERT(datetime,N'1985-08-04',126),N'Francisca Maria Pereira de Sousa',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-037-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-037.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-037. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-038: https://drive.google.com/file/d/1zJ4xdDbuujdd69OwSY6xKW9kl42105WX/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1zJ4xdDbuujdd69OwSY6xKW9kl42105WX') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-038.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1zJ4xdDbuujdd69OwSY6xKW9kl42105WX';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 18-08-25 P33 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-08-18T05:00:00',126),N'Finalizado',N'161/2025',N'P33',N'ETL:SOE II:DRIVE:1zJ4xdDbuujdd69OwSY6xKW9kl42105WX',N'Chácara Ctarque, Rua do Bakuk, Santa Maria/DF',N'Chácara Ctarque, Rua do Bakuk, Santa Maria/DF',N'https://maps.app.goo.gl/S6x5ekDUpdehKkaYA',-16.0394319,-47.9869205,N'Importação histórica: SOEII-038. Origem: https://drive.google.com/file/d/1zJ4xdDbuujdd69OwSY6xKW9kl42105WX/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 18-08-25 P33 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01512067164') > 1 THROW 51000, 'CPF duplicado: SOEII-038. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01512067164';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DANIEL MOREIRA DA SILVA',NULL,N'01512067164',NULL,CONVERT(datetime,N'1985-07-02',126),N'Jane Moreira da Silva',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'DANIEL MOREIRA DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1985-07-02',126),DataNascimento),NomeMae=COALESCE(N'Jane Moreira da Silva',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-038-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-038.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-038. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-039: https://drive.google.com/file/d/1b6CPe79uMvhwBEG6yFRDxy7XSkwoXaSg/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1b6CPe79uMvhwBEG6yFRDxy7XSkwoXaSg') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-039.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1b6CPe79uMvhwBEG6yFRDxy7XSkwoXaSg';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 29-07-25 P3 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-07-29T05:00:00',126),N'Finalizado',N'148/2025',N'P3',N'ETL:SOE II:DRIVE:1b6CPe79uMvhwBEG6yFRDxy7XSkwoXaSg',N'Quadra 06 Conjunto. 06 Lote 10, Setor Leste, Estrutural/DF',N'Quadra 06 Conjunto. 06 Lote 10, Setor Leste, Estrutural/DF
•',N'https://maps.app.goo.gl/BJzkQpAEk4kaotsK9',-15.7806630,-47.9913020,N'Importação histórica: SOEII-039. Origem: https://drive.google.com/file/d/1b6CPe79uMvhwBEG6yFRDxy7XSkwoXaSg/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 29-07-25 P3 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ANTÔNIO CARLOS RODRIGUES DOS SANTOS',NULL,NULL,NULL,CONVERT(datetime,N'2006-08-09',126),N'Maria Rodrigues dos Santos',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-039-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-039.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-039. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-040: https://drive.google.com/file/d/1ciTO5IIiS5kOcaKKuc6HJmG2PCohVSuq/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ciTO5IIiS5kOcaKKuc6HJmG2PCohVSuq') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-040.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ciTO5IIiS5kOcaKKuc6HJmG2PCohVSuq';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 25-07-25 P26 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-07-25T05:30:00',126),N'Finalizado',N'147/2025',N'P26',N'ETL:SOE II:DRIVE:1ciTO5IIiS5kOcaKKuc6HJmG2PCohVSuq',N'QR 415, Conjunto 17, Lote 38 – Samambaia Norte',N'QR 415, Conjunto 17, Lote 38 – Samambaia Norte
•',N'https://maps.app.goo.gl/FEPkbNmAddavhwcV9',-15.8786830,-48.1146990,N'Importação histórica: SOEII-040. Origem: https://drive.google.com/file/d/1ciTO5IIiS5kOcaKKuc6HJmG2PCohVSuq/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 25-07-25 P26 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'09885976167') > 1 THROW 51000, 'CPF duplicado: SOEII-040. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'09885976167';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'BRUNO HENRIQUE ALVES DA SILVA',NULL,N'09885976167',NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'BRUNO HENRIQUE ALVES DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-040-1',NULL);
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05681484106') > 1 THROW 51000, 'CPF duplicado: SOEII-040. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05681484106';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MARCIO LUCAS ALVES BIZERRA DO NASCIMENTO',NULL,N'05681484106',NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'MARCIO LUCAS ALVES BIZERRA DO NASCIMENTO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-040-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-040.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-040. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-041: https://drive.google.com/file/d/1BpzpfC4g_uCPrLTis3VUq5zrP0-eJM_y/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1BpzpfC4g_uCPrLTis3VUq5zrP0-eJM_y') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-041.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1BpzpfC4g_uCPrLTis3VUq5zrP0-eJM_y';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 18-07-25 P19 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-07-18T04:40:00',126),N'Finalizado',N'143/2025',N'P19',N'ETL:SOE II:DRIVE:1BpzpfC4g_uCPrLTis3VUq5zrP0-eJM_y',N'QNQ 6, CONJUNTO2,CASA 06,CEILÂNDIA/DF',N'QNQ 6, CONJUNTO2,CASA 06,CEILÂNDIA/DF
•',N'https://maps.app.goo.gl/wXnJgYK197ZEcUiL8',-15.8084140,-48.1488570,N'Importação histórica: SOEII-041. Origem: https://drive.google.com/file/d/1BpzpfC4g_uCPrLTis3VUq5zrP0-eJM_y/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 18-07-25 P19 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'WALISSON BATISTA DE ALMEIDA',N'BRUGUELO',NULL,N'4039074',CONVERT(datetime,N'1998-01-21',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-041-1',N'FiliacaoTexto: IRANEIDE BATISTA DA SILVA');
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05320260121') > 1 THROW 51000, 'CPF duplicado: SOEII-041. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05320260121';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'CINARA BARBOSA VIEIRA DE FARIA',NULL,N'05320260121',N'3237460',CONVERT(datetime,N'1996-09-07',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'CINARA BARBOSA VIEIRA DE FARIA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3237460',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1996-09-07',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-041-2',N'FiliacaoTexto: MARISE DA SILVA BARBOSA');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-041.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-041. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-042: https://drive.google.com/file/d/1Co-cf7sPp8ky9K2Ekneq2_Y0SK5aW9r9/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Co-cf7sPp8ky9K2Ekneq2_Y0SK5aW9r9') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-042.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Co-cf7sPp8ky9K2Ekneq2_Y0SK5aW9r9';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 11-07-25 P9 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-07-11T05:00:00',126),N'Finalizado',N'140/2025',N'P9',N'ETL:SOE II:DRIVE:1Co-cf7sPp8ky9K2Ekneq2_Y0SK5aW9r9',N'Qd 10 Conj. C Cs 34 – Varjão/DF',N'Qd 10 Conj. C Cs 34 – Varjão/DF',N'https://maps.app.goo.gl/z6x8FHerNvGaMqLX8',-15.7077859,-47.8815852,N'Importação histórica: SOEII-042. Origem: https://drive.google.com/file/d/1Co-cf7sPp8ky9K2Ekneq2_Y0SK5aW9r9/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 11-07-25 P9 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'CLEITON RIBEIRO GAMA',NULL,NULL,N'3.517.525 SSP/DF',CONVERT(datetime,N'1998-05-31',126),N'Sebastiana Valdelice Ribeiro',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-042-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-042.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-042. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-043: https://drive.google.com/file/d/1CuCnmtKykZNRsOCYqkUtUBj-ZT9Ckuq7/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1CuCnmtKykZNRsOCYqkUtUBj-ZT9Ckuq7') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-043.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1CuCnmtKykZNRsOCYqkUtUBj-ZT9Ckuq7';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 09-07-25 P17 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-07-09T05:00:00',126),N'Finalizado',N'138/2025',N'P17',N'ETL:SOE II:DRIVE:1CuCnmtKykZNRsOCYqkUtUBj-ZT9Ckuq7',N'QNL 18, CONJUNTO D, CASA 15, TAGUATINGA/DF',N'QNL 18, CONJUNTO D, CASA 15, TAGUATINGA/DF
•',N'https://maps.app.goo.gl/4sJi39UUEHxKannU9',-15.8299167,-48.0884444,N'Importação histórica: SOEII-043. Origem: https://drive.google.com/file/d/1CuCnmtKykZNRsOCYqkUtUBj-ZT9Ckuq7/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 09-07-25 P17 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02904755110') > 1 THROW 51000, 'CPF duplicado: SOEII-043. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02904755110';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DANIEL GOMES TEIXEIRA DA CRUZ',NULL,N'02904755110',N'4212045/DF',NULL,N'Cristina Teixeira da Cruz',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'DANIEL GOMES TEIXEIRA DA CRUZ',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'4212045/DF',RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(N'Cristina Teixeira da Cruz',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-043-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-043.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-043. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-044: https://drive.google.com/file/d/1sR4IlLRoTQyUS1Cj0PWU9QSNkxF2Zp1A/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1sR4IlLRoTQyUS1Cj0PWU9QSNkxF2Zp1A') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-044.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1sR4IlLRoTQyUS1Cj0PWU9QSNkxF2Zp1A';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-07-25 CORD - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-07-08T04:30:00',126),N'Finalizado',N'136/2025',N'CORD',N'ETL:SOE II:DRIVE:1sR4IlLRoTQyUS1Cj0PWU9QSNkxF2Zp1A',N'QR 829/833 CONJUNTO 5 CASA 34 – SAMAMBAIA',N'QR 829/833 CONJUNTO 5 CASA 34 – SAMAMBAIA',N'https://maps.app.goo.gl/QCdLvoGVkGgEm6796',-15.8876600,-48.1445200,N'Importação histórica: SOEII-044. Origem: https://drive.google.com/file/d/1sR4IlLRoTQyUS1Cj0PWU9QSNkxF2Zp1A/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-07-25 CORD - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03909783376') > 1 THROW 51000, 'CPF duplicado: SOEII-044. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03909783376';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'THYAGO HENRIQUE SOARES CAVALCANTE',NULL,N'03909783376',N'4.213.365 SSP/DF',CONVERT(datetime,N'1988-12-20',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'THYAGO HENRIQUE SOARES CAVALCANTE',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'4.213.365 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1988-12-20',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-044-1',N'FiliacaoTexto: MARIA IZABEL SOARES CAVALCANTE e GILBERTO SOARES CAVALCANTE');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-044.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-044. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-045: https://drive.google.com/file/d/184HuCdoweKCPdSq4RIKwTQEj8EtUjra0/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:184HuCdoweKCPdSq4RIKwTQEj8EtUjra0') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-045.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:184HuCdoweKCPdSq4RIKwTQEj8EtUjra0';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-06-25 P11 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-06-26T04:30:00',126),N'Finalizado',N'128/2025',N'P11',N'ETL:SOE II:DRIVE:184HuCdoweKCPdSq4RIKwTQEj8EtUjra0',N'QUADRA 3, CONJUNTO B, CASA 30, CANDANGOLÂNDIA-DF',N'QUADRA 3, CONJUNTO B, CASA 30, CANDANGOLÂNDIA-DF
•',N'https://maps.app.goo.gl/K6LbkDFSmRc7geh36',-15.8527000,-47.9519120,N'Importação histórica: SOEII-045. Origem: https://drive.google.com/file/d/184HuCdoweKCPdSq4RIKwTQEj8EtUjra0/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-06-25 P11 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GIAN LUCAS BARBOSA FERREIRA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-045-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-045.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-045. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-046: https://drive.google.com/file/d/16VoifbwwpTun9R3COJhIzrK3csafJCgn/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:16VoifbwwpTun9R3COJhIzrK3csafJCgn') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-046.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:16VoifbwwpTun9R3COJhIzrK3csafJCgn';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 17-06-25 P26 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-06-17T05:00:00',126),N'Finalizado',N'124/2025',N'P26',N'ETL:SOE II:DRIVE:16VoifbwwpTun9R3COJhIzrK3csafJCgn',N'QR 309, Conjunto 09, Casa 16, SAMAMABAIA/DF',N'QR 309, Conjunto 09, Casa 16, SAMAMABAIA/DF
•',N'https://maps.app.goo.gl/cMNY3HGV5qD3Qhp26',-15.8879540,-48.0997910,N'Importação histórica: SOEII-046. Origem: https://drive.google.com/file/d/16VoifbwwpTun9R3COJhIzrK3csafJCgn/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 17-06-25 P26 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04729104188') > 1 THROW 51000, 'CPF duplicado: SOEII-046. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04729104188';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DAVYSSON VICTOR ARAÚJO BARBOSA',NULL,N'04729104188',N'3578829 SSP/DF',CONVERT(datetime,N'2001-04-10',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'DAVYSSON VICTOR ARAÚJO BARBOSA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3578829 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-04-10',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-046-1',N'FiliacaoTexto: Marta Rafaela Araújo da Rocha Silva e David dos Santos Barbosa');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-046.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-046. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-047: https://drive.google.com/file/d/1h4zoVO7ET0UiAbx7aKU0sIn6rE0rWFDp/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1h4zoVO7ET0UiAbx7aKU0sIn6rE0rWFDp') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-047.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1h4zoVO7ET0UiAbx7aKU0sIn6rE0rWFDp';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 11-06-25 P5 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-06-11T04:30:00',126),N'Finalizado',N'118/2025',N'P5',N'ETL:SOE II:DRIVE:1h4zoVO7ET0UiAbx7aKU0sIn6rE0rWFDp',N'QR 321, CONJUNTO 10, CASA 04, SAMAMBAIA/DF',N'QR 321, CONJUNTO 10, CASA 04, SAMAMBAIA/DF
•',N'https://maps.app.goo.gl/KZk7Lnku55spKc2fA',-15.8942350,-48.1176030,N'Importação histórica: SOEII-047. Origem: https://drive.google.com/file/d/1h4zoVO7ET0UiAbx7aKU0sIn6rE0rWFDp/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 11-06-25 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06001834164') > 1 THROW 51000, 'CPF duplicado: SOEII-047. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06001834164';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PABLO ERICK FERREIRA DE LIMA',NULL,N'06001834164',N'3417408 SSP/DF',NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'PABLO ERICK FERREIRA DE LIMA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3417408 SSP/DF',RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-047-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-047.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-047. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-048: https://drive.google.com/file/d/1hrmz7w4YJ8eC0SZllm0SlDkygoDY9VAc/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1hrmz7w4YJ8eC0SZllm0SlDkygoDY9VAc') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-048.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1hrmz7w4YJ8eC0SZllm0SlDkygoDY9VAc';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 14-05-25 CORD - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-05-14T05:00:00',126),N'Finalizado',N'097/2025',N'CORD',N'ETL:SOE II:DRIVE:1hrmz7w4YJ8eC0SZllm0SlDkygoDY9VAc',N'QD 06 CONJUNTO 22 LOTE 13 – SETOR LESTE - ESTRUTURAL/DF',N'QD 06 CONJUNTO 22 LOTE 13 – SETOR LESTE - ESTRUTURAL/DF
•',N'https://maps.app.goo.gl/ut5RMH5mQ1BmBxpp9',-15.7813380,-47.9888350,N'Importação histórica: SOEII-048. Origem: https://drive.google.com/file/d/1hrmz7w4YJ8eC0SZllm0SlDkygoDY9VAc/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 14-05-25 CORD - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06454415112') > 1 THROW 51000, 'CPF duplicado: SOEII-048. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06454415112';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JOÃO CARLOS DE OLIVEIRA ALVES',NULL,N'06454415112',N'3.507.800/SSP/DF',CONVERT(datetime,N'1996-03-30',126),N'Ana Cleia de Oliveira Alves',N'Não declarado',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'JOÃO CARLOS DE OLIVEIRA ALVES',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3.507.800/SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1996-03-30',126),DataNascimento),NomeMae=COALESCE(N'Ana Cleia de Oliveira Alves',NomeMae),NomePai=COALESCE(N'Não declarado',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-048-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-048.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-048. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-049: https://drive.google.com/file/d/1aGu55djpaK18hr5MENBz1NKaJDxwq4s0/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1aGu55djpaK18hr5MENBz1NKaJDxwq4s0') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-049.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1aGu55djpaK18hr5MENBz1NKaJDxwq4s0';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 06-05-25 P33 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-05-06T05:00:00',126),N'Finalizado',N'090/2025',N'P33',N'ETL:SOE II:DRIVE:1aGu55djpaK18hr5MENBz1NKaJDxwq4s0',N'Rua 30, Quadra 14, Lote 11, Ocidental Park, Cidade Ocidental/GO.',N'Rua 30, Quadra 14, Lote 11, Ocidental Park, Cidade Ocidental/GO.',N'https://maps.app.goo.gl/NzUQw4ZgqU99QZSz6',-16.1228040,-47.9436410,N'Importação histórica: SOEII-049. Origem: https://drive.google.com/file/d/1aGu55djpaK18hr5MENBz1NKaJDxwq4s0/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 06-05-25 P33 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04969594171') > 1 THROW 51000, 'CPF duplicado: SOEII-049. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04969594171';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MANOEL FRANCISCO PESSOA',NULL,N'04969594171',N'3.261.747 - SSP/DF',CONVERT(datetime,N'1994-09-21',126),N'Francisca Maria Pessoa',N'Valdeci Francisco de Oliveira',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'MANOEL FRANCISCO PESSOA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3.261.747 - SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1994-09-21',126),DataNascimento),NomeMae=COALESCE(N'Francisca Maria Pessoa',NomeMae),NomePai=COALESCE(N'Valdeci Francisco de Oliveira',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-049-1',NULL);
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05479028162') > 1 THROW 51000, 'CPF duplicado: SOEII-049. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05479028162';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ANTONIO CARLOS PESSOA',NULL,N'05479028162',N'3.276.448 - SSP/DF',CONVERT(datetime,N'1996-01-29',126),N'Francisca Maria Pessoa',N'Valdeci Francisco de Oliveira',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ANTONIO CARLOS PESSOA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3.276.448 - SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1996-01-29',126),DataNascimento),NomeMae=COALESCE(N'Francisca Maria Pessoa',NomeMae),NomePai=COALESCE(N'Valdeci Francisco de Oliveira',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-049-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-049.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-049. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-050: https://drive.google.com/file/d/1M8oozV4zZ-VmuNRUj2g7MTnRKhsiQJwu/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1M8oozV4zZ-VmuNRUj2g7MTnRKhsiQJwu') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-050.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1M8oozV4zZ-VmuNRUj2g7MTnRKhsiQJwu';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-04-25 DECOR - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-04-30T05:00:00',126),N'Finalizado',N'087/2025',N'DECOR',N'ETL:SOE II:DRIVE:1M8oozV4zZ-VmuNRUj2g7MTnRKhsiQJwu',N'QNQ 3, CONJUNTO 5, LOTE 16 – CEILÂNDIA/DF',N'QNQ 3, CONJUNTO 5, LOTE 16 – CEILÂNDIA/DF',N'https://maps.app.goo.gl/7ZKCLfFdotDG2b5r6',-15.8042860,-48.1432730,N'Importação histórica: SOEII-050. Origem: https://drive.google.com/file/d/1M8oozV4zZ-VmuNRUj2g7MTnRKhsiQJwu/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-04-25 DECOR - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03067417178') > 1 THROW 51000, 'CPF duplicado: SOEII-050. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03067417178';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MICHAEL DOUGLAS LOPES DE SOUSA',NULL,N'03067417178',N'2.606.222/SSP/DF',CONVERT(datetime,N'1991-03-08',126),N'Elza Maria Araújo Lopes de Sousa',N'Francisco Teixeira de Sousa',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'MICHAEL DOUGLAS LOPES DE SOUSA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.606.222/SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1991-03-08',126),DataNascimento),NomeMae=COALESCE(N'Elza Maria Araújo Lopes de Sousa',NomeMae),NomePai=COALESCE(N'Francisco Teixeira de Sousa',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-050-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-050.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-050. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-051: https://drive.google.com/file/d/14dqteEAYDz8WpsPa8RC0-qbp_Hu1N2KU/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:14dqteEAYDz8WpsPa8RC0-qbp_Hu1N2KU') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-051.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:14dqteEAYDz8WpsPa8RC0-qbp_Hu1N2KU';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 10-04-25 P32 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-04-10T04:30:00',126),N'Finalizado',N'071/2025',N'P32',N'ETL:SOE II:DRIVE:14dqteEAYDz8WpsPa8RC0-qbp_Hu1N2KU',N'QR 311, Conjunto 07, Casa 16, SAMAMABAIA SUL/DF',N'QR 311, Conjunto 07, Casa 16, SAMAMABAIA SUL/DF
•',N'https://goo.gl/maps/Kpqs5u5w2GQ7KmyJ9?g_st=aw',-15.8894710,-48.1032130,N'Importação histórica: SOEII-051. Origem: https://drive.google.com/file/d/14dqteEAYDz8WpsPa8RC0-qbp_Hu1N2KU/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 10-04-25 P32 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JEILSON BATISTA CAPUCHINHO',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-051-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-051.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-051. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-052: https://drive.google.com/file/d/1LPr-QHOCdeYq8K6SHvtfG89ZcQwqGbdS/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1LPr-QHOCdeYq8K6SHvtfG89ZcQwqGbdS') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-052.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1LPr-QHOCdeYq8K6SHvtfG89ZcQwqGbdS';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-03-25 DECOR - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-03-28T04:30:00',126),N'Finalizado',N'061/2025',N'DECOR',N'ETL:SOE II:DRIVE:1LPr-QHOCdeYq8K6SHvtfG89ZcQwqGbdS',N'QUADRA 18 CONJUNTO I LOTE 14 – ARAPOANGA / PLANALTINA/DF
-',N'QUADRA 18 CONJUNTO I LOTE 14 – ARAPOANGA / PLANALTINA/DF
-',N'https://maps.app.goo.gl/afEwqitneCj8vVPBA',-15.6400360,-47.6358040,N'Importação histórica: SOEII-052. Origem: https://drive.google.com/file/d/1LPr-QHOCdeYq8K6SHvtfG89ZcQwqGbdS/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-03-25 DECOR - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ALEX AMANÇO DE SOUZA',NULL,NULL,NULL,CONVERT(datetime,N'1983-05-14',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-052-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-052.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-052. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-053: https://drive.google.com/file/d/1k_c4AoblGMlvYHvNfC2N2Cu-949qXEBO/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1k_c4AoblGMlvYHvNfC2N2Cu-949qXEBO') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-053.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1k_c4AoblGMlvYHvNfC2N2Cu-949qXEBO';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 20-03-25 P33 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-03-20T05:00:00',126),N'Finalizado',N'056/2025',N'P33',N'ETL:SOE II:DRIVE:1k_c4AoblGMlvYHvNfC2N2Cu-949qXEBO',N'QR 201, CONJUNTO E, LOTE 03, SANTA MARIA/DF
-',N'QR 201, CONJUNTO E, LOTE 03, SANTA MARIA/DF
-',N'https://maps.app.goo.gl/RYaX8Udb5z9vJqRZA',-16.0447120,-48.0320650,N'Importação histórica: SOEII-053. Origem: https://drive.google.com/file/d/1k_c4AoblGMlvYHvNfC2N2Cu-949qXEBO/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 20-03-25 P33 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ANDRE CARLOS FERREIRA DA SILVA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-053-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-053.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-053. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-054: https://drive.google.com/file/d/1yGogJIhycV5J3KHojvEY2A2vCaJQliPf/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1yGogJIhycV5J3KHojvEY2A2vCaJQliPf') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-054.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1yGogJIhycV5J3KHojvEY2A2vCaJQliPf';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 07-03-25 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-03-07T05:30:00',126),N'Finalizado',N'049/2025',N'P8',N'ETL:SOE II:DRIVE:1yGogJIhycV5J3KHojvEY2A2vCaJQliPf',N'Quadra 04, conjunto 11, Casa 26, Setor Leste, Estrutural',N'Quadra 04, conjunto 11, Casa 26, Setor Leste, Estrutural
•',N'https://maps.app.goo.gl/nsdmr8mtRavJBLtM6',-15.7843270,-47.9899900,N'Importação histórica: SOEII-054. Origem: https://drive.google.com/file/d/1yGogJIhycV5J3KHojvEY2A2vCaJQliPf/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 07-03-25 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MARIA CLARA GONÇALVES DE OLIVEIRA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-054-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-054.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-054. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-055: https://drive.google.com/file/d/1orR3JFd14TGVp5CPPiVlpW23re4xCdX6/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1orR3JFd14TGVp5CPPiVlpW23re4xCdX6') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-055.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1orR3JFd14TGVp5CPPiVlpW23re4xCdX6';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-02-25 P33 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-02-28T04:30:00',126),N'Finalizado',N'045/2025',N'P33',N'ETL:SOE II:DRIVE:1orR3JFd14TGVp5CPPiVlpW23re4xCdX6',N'QUADRA 404, CONJUNTO 8, CASA 18, RECANTO DA EMAS/DF',N'QUADRA 404, CONJUNTO 8, CASA 18, RECANTO DA EMAS/DF
•',N'https://maps.app.goo.gl/gPMQNqpPf2TZzTsM8',-15.9132150,-48.0610790,N'Importação histórica: SOEII-055. Origem: https://drive.google.com/file/d/1orR3JFd14TGVp5CPPiVlpW23re4xCdX6/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-02-25 P33 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'WANDERSON KAÍQUE RIBEIRO DA SILVA',NULL,NULL,NULL,NULL,N'Maria Lucia da Silva',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-055-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-055.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-055. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-058: https://drive.google.com/file/d/1QBrRsKoN4mZvm1ABb6Ulkr9Yorv_Cbu9/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1QBrRsKoN4mZvm1ABb6Ulkr9Yorv_Cbu9') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-058.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1QBrRsKoN4mZvm1ABb6Ulkr9Yorv_Cbu9';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 14-02-25 P23 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2025-02-14T04:30:00',126),N'Finalizado',N'029/2025',N'P23',N'ETL:SOE II:DRIVE:1QBrRsKoN4mZvm1ABb6Ulkr9Yorv_Cbu9',N'SHPS CHÁCARA 94, RUA 03, PRIMEIRO BECO, ULTIMA CASA DO BECO, CEILANDIA/DF',N'SHPS CHÁCARA 94, RUA 03, PRIMEIRO BECO, ULTIMA CASA DO BECO, CEILANDIA/DF
•',N'https://maps.app.goo.gl/UDPD8xJrWvMjpG6q9',-15.8633010,-48.1172740,N'Importação histórica: SOEII-058. Origem: https://drive.google.com/file/d/1QBrRsKoN4mZvm1ABb6Ulkr9Yorv_Cbu9/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 14-02-25 P23 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'LUIZ AUGUSTO BEZERRA DE SOUZA',N'DEDÉ',NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-058-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-058.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-058. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-059: https://drive.google.com/file/d/1V8LmMA7ssaYEI9daPIUVgssHnSbYMdho/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1V8LmMA7ssaYEI9daPIUVgssHnSbYMdho') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-059.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1V8LmMA7ssaYEI9daPIUVgssHnSbYMdho';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 07-02-25 P5 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2025-02-07T05:00:00',126),N'Finalizado',N'025/2025',N'P5',N'ETL:SOE II:DRIVE:1V8LmMA7ssaYEI9daPIUVgssHnSbYMdho',N'QUADRA 1 CONJUNTO C1 CASA 11. SOBRADINHO',N'QUADRA 1 CONJUNTO C1 CASA 11. SOBRADINHO
•',N'https://maps.app.goo.gl/dFjGdNaxa84cbVRQA',-15.6568910,-47.8086560,N'Importação histórica: SOEII-059. Origem: https://drive.google.com/file/d/1V8LmMA7ssaYEI9daPIUVgssHnSbYMdho/view
Ressalva da conferência: Link ALVO do resumo difere do link da seção Endereço; confirmar o ponto.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 07-02-25 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PAULO GABRIEL MEDEIROS MOREIRA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-059-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-059.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-059. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-060: https://drive.google.com/file/d/11SoubTVnGzZYP3IQvOx6-OLEaTZDTw1q/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:11SoubTVnGzZYP3IQvOx6-OLEaTZDTw1q') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-060.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:11SoubTVnGzZYP3IQvOx6-OLEaTZDTw1q';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 24-11-26 P30 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-11-24T05:15:00',126),N'Finalizado',N'206/2026',N'P30',N'ETL:SOE II:DRIVE:11SoubTVnGzZYP3IQvOx6-OLEaTZDTw1q',N'Quadra 03, Conjunto 03, Rua 02, Casa 22, Morro da Cruz – São Sebastião/DF',N'Quadra 03, Conjunto 03, Rua 02, Casa 22, Morro da Cruz – São Sebastião/DF
•',N'https://maps.app.goo.gl/sWtGpndHp1pD1SrY6',-15.9176970,-47.7693230,N'Importação histórica: SOEII-060. Origem: https://drive.google.com/file/d/11SoubTVnGzZYP3IQvOx6-OLEaTZDTw1q/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 24-11-26 P30 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07701724150') > 1 THROW 51000, 'CPF duplicado: SOEII-060. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07701724150';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DANIEL DE ANDRADE DOS SANTOS',NULL,N'07701724150',NULL,CONVERT(datetime,N'2001-02-15',126),N'Maria de Lourdes da Conceição',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'DANIEL DE ANDRADE DOS SANTOS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-02-15',126),DataNascimento),NomeMae=COALESCE(N'Maria de Lourdes da Conceição',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-060-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-060.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-060. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-061: https://drive.google.com/file/d/1Hb8Hdc5CdS5Sf5ev6S7zERrcCnZWeUAG/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Hb8Hdc5CdS5Sf5ev6S7zERrcCnZWeUAG') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-061.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Hb8Hdc5CdS5Sf5ev6S7zERrcCnZWeUAG';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-11-26 P9 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-11-05T04:30:00',126),N'Finalizado',N'195/2026',N'P9',N'ETL:SOE II:DRIVE:1Hb8Hdc5CdS5Sf5ev6S7zERrcCnZWeUAG',N'Quadra 02, Conjunto 04, Casa 25, Vila Denocs - Sobradinho/DF',N'Quadra 02, Conjunto 04, Casa 25, Vila Denocs - Sobradinho/DF
•',N'https://maps.app.goo.gl/jxk53f7NpYP6FnXG6',-15.6635520,-47.7981590,N'Importação histórica: SOEII-061. Origem: https://drive.google.com/file/d/1Hb8Hdc5CdS5Sf5ev6S7zERrcCnZWeUAG/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-11-26 P9 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03909862160') > 1 THROW 51000, 'CPF duplicado: SOEII-061. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03909862160';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'FRANCICARLA PEREIRA DA SILVA',NULL,N'03909862160',N'2.634.275 SSP/DF',CONVERT(datetime,N'1991-07-12',126),N'Maria de Lourdes da Conceição',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'FRANCICARLA PEREIRA DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.634.275 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1991-07-12',126),DataNascimento),NomeMae=COALESCE(N'Maria de Lourdes da Conceição',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-061-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-061.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-061. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-062: https://drive.google.com/file/d/1OQRdtpyWg36DbKjjLfW8ckyqumxC6q_T/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1OQRdtpyWg36DbKjjLfW8ckyqumxC6q_T') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-062.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1OQRdtpyWg36DbKjjLfW8ckyqumxC6q_T';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-10-26 P33 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-10-28T20:00:00',126),N'Finalizado',N'191/2026',N'P33',N'ETL:SOE II:DRIVE:1OQRdtpyWg36DbKjjLfW8ckyqumxC6q_T',N'QR 204, Conjunto I, Lote 11, Santa Maria/DF:
(Foto mais recente)
Foto google Maps (2018)
4. DETALHES PORTÃO:
APARENTA SER
UMA FECHADURA
E UM PORTÃO
SOCIAL.
APARENTA SER
UMA
FECHADURA
DO PORTÃO DE
VEÍCULO ( “DE
CORRER”
- GRADE FIXA
POSSÍVEL ACESSO AO CADEADO:
PINO:
PORTA
VISÃO SUPERIOR:
➔Sem local visível de fuga. O corredor com a seta é da casa do vizinho e
aparentemente não comunica com a casa do alvo.
5. ROTAS
P33 → ALVO
6. DROP OFF
DROP OFF
ALVO
ALVO
33ª DP
➔ ZPH:
➔
650 M – 3 MIN
ZPH - QUADRA
ALVO
ZPH
ESTACIONAMENTO
ESPAÇOSO AO LADO.
(ZPH 2)
TERRENO GRANDE E
VAZIO .
ROTAS:
➔ D.O.E. PARA P33:
➔ DE P33 PARA O DROP OFF:
➔ ALVO:
➔
→ ZPH:
➔ DO ALVO PARA A ZPH:
➔',N'QR 204, Conjunto I, Lote 11, Santa Maria/DF:
(Foto mais recente)

Foto google Maps (2018)
4. DETALHES PORTÃO:
APARENTA SER
UMA FECHADURA
E UM PORTÃO
SOCIAL.
APARENTA SER
UMA
FECHADURA
DO PORTÃO DE
VEÍCULO ( “DE
CORRER”
- GRADE FIXA
POSSÍVEL ACESSO AO CADEADO:
PINO:
PORTA
VISÃO SUPERIOR:
➔Sem local visível de fuga. O corredor com a seta é da casa do vizinho e
aparentemente não comunica com a casa do alvo.
5. ROTAS
P33 → ALVO
6. DROP OFF

DROP OFF
ALVO
ALVO
33ª DP
➔ ZPH:
➔ 
650 M – 3 MIN
ZPH - QUADRA
ALVO
ZPH
ESTACIONAMENTO
ESPAÇOSO AO LADO.
(ZPH 2)
TERRENO GRANDE E
VAZIO .
ROTAS:
➔ D.O.E. PARA P33:

➔ DE P33 PARA O DROP OFF:

➔ ALVO:
➔ 
→ ZPH:

➔ DO ALVO PARA A ZPH:
➔',N'https://www.google.com/maps?q=-16.0329876,-48.0318914',-16.0329876,-48.0318914,N'Importação histórica: SOEII-062. Origem: https://drive.google.com/file/d/1OQRdtpyWg36DbKjjLfW8ckyqumxC6q_T/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-10-26 P33 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'83273123168') > 1 THROW 51000, 'CPF duplicado: SOEII-062. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'83273123168';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ALEXANDRE DE JESUS',NULL,N'83273123168',N'83273123168 DF',CONVERT(datetime,N'1979-11-09',126),N'EDNA EUNICE DE JESUS',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ALEXANDRE DE JESUS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'83273123168 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1979-11-09',126),DataNascimento),NomeMae=COALESCE(N'EDNA EUNICE DE JESUS',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-062-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-062.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-062. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-063: https://drive.google.com/file/d/1QCkdBluCImnvmssh_D2ocByImrXD0hWH/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1QCkdBluCImnvmssh_D2ocByImrXD0hWH') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-063.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1QCkdBluCImnvmssh_D2ocByImrXD0hWH';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 20-10-26 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-10-20T05:00:00',126),N'Finalizado',N'185/2026',N'P8',N'ETL:SOE II:DRIVE:1QCkdBluCImnvmssh_D2ocByImrXD0hWH',N'QR 203, Conjunto 8, Casa 32, Samambaia Norte/DF',N'QR 203, Conjunto 8, Casa 32, Samambaia Norte/DF
•',N'https://maps.app.goo.gl/9axB2D5uwBKrWEVu6',-15.8764830,-48.0956330,N'Importação histórica: SOEII-063. Origem: https://drive.google.com/file/d/1QCkdBluCImnvmssh_D2ocByImrXD0hWH/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 20-10-26 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71110859147') > 1 THROW 51000, 'CPF duplicado: SOEII-063. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71110859147';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'SEBASTIÃO GRIGÓRIO DOS SANTOS JUNIOR',NULL,N'71110859147',NULL,CONVERT(datetime,N'1999-08-08',126),N'Maria José Lourenço das Neves',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'SEBASTIÃO GRIGÓRIO DOS SANTOS JUNIOR',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1999-08-08',126),DataNascimento),NomeMae=COALESCE(N'Maria José Lourenço das Neves',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-063-1',NULL);
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'10926583603') > 1 THROW 51000, 'CPF duplicado: SOEII-063. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'10926583603';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JOICE LOPES MAGALHÃES',NULL,N'10926583603',NULL,CONVERT(datetime,N'1995-06-13',126),N'Ida Santana Lopes Magalhães',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'JOICE LOPES MAGALHÃES',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1995-06-13',126),DataNascimento),NomeMae=COALESCE(N'Ida Santana Lopes Magalhães',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-063-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-063.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-063. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-064: https://drive.google.com/file/d/1kkHz4JHO0iRzqiQS7FGI03AnBvtu30ev/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1kkHz4JHO0iRzqiQS7FGI03AnBvtu30ev') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-064.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1kkHz4JHO0iRzqiQS7FGI03AnBvtu30ev';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-10-26 P33 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-10-15T04:00:00',126),N'Finalizado',N'179/2026',N'P33',N'ETL:SOE II:DRIVE:1kkHz4JHO0iRzqiQS7FGI03AnBvtu30ev',N'ESTANCIA V, MODULO 17, LOTE 10, PLANALTINA/DF',N'ESTANCIA V, MODULO 17, LOTE 10, PLANALTINA/DF
•',N'https://maps.app.goo.gl/9ockZXav4CZVD2Fb9',-15.6134250,-47.6886400,N'Importação histórica: SOEII-064. Origem: https://drive.google.com/file/d/1kkHz4JHO0iRzqiQS7FGI03AnBvtu30ev/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-10-26 P33 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GUSTAVO JUNIOR PEREIRA',NULL,NULL,N'4291378',CONVERT(datetime,N'2003-08-14',126),N'Rosa Odete Pereira',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-064-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GUILHERME ROBERT PEREIRA',NULL,NULL,N'3212306',CONVERT(datetime,N'1995-11-17',126),N'Rosa Odete Pereira',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-064-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-064.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-064. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-065: https://drive.google.com/file/d/1ldKFbgYaA0l8-5UmTiGOln3jAw95pKcu/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ldKFbgYaA0l8-5UmTiGOln3jAw95pKcu') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-065.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ldKFbgYaA0l8-5UmTiGOln3jAw95pKcu';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 14-10-26 P12 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-10-14T04:30:00',126),N'Finalizado',N'178/2026',N'P12',N'ETL:SOE II:DRIVE:1ldKFbgYaA0l8-5UmTiGOln3jAw95pKcu',N'QSC 19, Chácara 27, Conjunto N, Lote 18-A – Taguatinga/DF',N'QSC 19, Chácara 27, Conjunto N, Lote 18-A – Taguatinga/DF
•',N'https://maps.app.goo.gl/VXB2sQXqCRhk7XZg6',-15.8441230,-48.0653790,N'Importação histórica: SOEII-065. Origem: https://drive.google.com/file/d/1ldKFbgYaA0l8-5UmTiGOln3jAw95pKcu/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 14-10-26 P12 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71210823144') > 1 THROW 51000, 'CPF duplicado: SOEII-065. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71210823144';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'LUAN ALVES RIBEIRO',NULL,N'71210823144',NULL,CONVERT(datetime,N'2005-06-23',126),N'Marlene Ribeiro da Rocha',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'LUAN ALVES RIBEIRO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2005-06-23',126),DataNascimento),NomeMae=COALESCE(N'Marlene Ribeiro da Rocha',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-065-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-065.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-065. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-066: https://drive.google.com/file/d/1Fj2e-5-QeEKsRU7lO3Ox4RZ4rCsLkKmx/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Fj2e-5-QeEKsRU7lO3Ox4RZ4rCsLkKmx') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-066.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Fj2e-5-QeEKsRU7lO3Ox4RZ4rCsLkKmx';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-10-26 DECOR - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-10-08T04:30:00',126),N'Finalizado',N'172/2026',N'DECOR',N'ETL:SOE II:DRIVE:1Fj2e-5-QeEKsRU7lO3Ox4RZ4rCsLkKmx',N'QD 804, Conjunto 6A, Casa 8, Recanto das Emas/DF',N'QD 804, Conjunto 6A, Casa 8, Recanto das Emas/DF
•',N'https://maps.app.goo.gl/MVZzki1FtEHvefsXA',-15.9217810,-48.0603880,N'Importação histórica: SOEII-066. Origem: https://drive.google.com/file/d/1Fj2e-5-QeEKsRU7lO3Ox4RZ4rCsLkKmx/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-10-26 DECOR - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04307419103') > 1 THROW 51000, 'CPF duplicado: SOEII-066. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04307419103';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RAFAEL LYNCON DO NASCIMENTO OLIVEIRA',N'MK',N'04307419103',NULL,CONVERT(datetime,N'1988-09-24',126),N'Irene Pereira do Nascimento',N'Laercio Oliveira da Silva',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RAFAEL LYNCON DO NASCIMENTO OLIVEIRA',Nome),Alcunha=COALESCE(N'MK',Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1988-09-24',126),DataNascimento),NomeMae=COALESCE(N'Irene Pereira do Nascimento',NomeMae),NomePai=COALESCE(N'Laercio Oliveira da Silva',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-066-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-066.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-066. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-067: https://drive.google.com/file/d/1_p_hxKqwIrAmmTkudnyaTm5NmWYII7Vs/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1_p_hxKqwIrAmmTkudnyaTm5NmWYII7Vs') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-067.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1_p_hxKqwIrAmmTkudnyaTm5NmWYII7Vs';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 16-09-26 P35 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-09-16T05:30:00',126),N'Finalizado',N'158/2026',N'P35',N'ETL:SOE II:DRIVE:1_p_hxKqwIrAmmTkudnyaTm5NmWYII7Vs',N'AR 19 CONJ. 01 CASA 20 - SOBRADINHO II',N'AR 19 CONJ. 01 CASA 20 - SOBRADINHO II
•',N'https://maps.app.goo.gl/8sU7ca4JKeS2rvg27',-15.6441550,-47.8182740,N'Importação histórica: SOEII-067. Origem: https://drive.google.com/file/d/1_p_hxKqwIrAmmTkudnyaTm5NmWYII7Vs/view
Ressalva da conferência: RG repetido com nomes diferentes em SOEII-067, SOEII-084, SOEII-087. Conferir o original.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 16-09-26 P35 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DIEGO CAMPOS NEGRÃO',NULL,NULL,N'2011454 SSP/DF',CONVERT(datetime,N'2001-05-28',126),N'Maria de Fátima Moura Campos',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-067-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-067.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-067. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-068: https://drive.google.com/file/d/1QBhReiO67gb2dLqeneUdstbHpCHnLL2s/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1QBhReiO67gb2dLqeneUdstbHpCHnLL2s') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-068.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1QBhReiO67gb2dLqeneUdstbHpCHnLL2s';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 04-09-26 P24 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-09-04T04:00:00',126),N'Finalizado',N'154/2026',N'P24',N'ETL:SOE II:DRIVE:1QBhReiO67gb2dLqeneUdstbHpCHnLL2s',N'QNR 4 CONJUNTO N LOTE 02 – CEILÂNDIA/DF',N'QNR 4 CONJUNTO N LOTE 02 – CEILÂNDIA/DF
•',N'https://maps.app.goo.gl/1Amrmq2wG2MnySRE7',-15.7992740,-48.1613340,N'Importação histórica: SOEII-068. Origem: https://drive.google.com/file/d/1QBhReiO67gb2dLqeneUdstbHpCHnLL2s/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 04-09-26 P24 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06262002103') > 1 THROW 51000, 'CPF duplicado: SOEII-068. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06262002103';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELIAS JOSÉ GONÇALVES',N'DENTÃO (Possui MP',N'06262002103',N'3344864 SSP/DF',CONVERT(datetime,N'1993-11-03',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELIAS JOSÉ GONÇALVES',Nome),Alcunha=COALESCE(N'DENTÃO (Possui MP',Alcunha),RG=COALESCE(N'3344864 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1993-11-03',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-068-1',N'FiliacaoTexto: Nair Luiz Gonçalves e Aécio José Gonçalves');
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06809241167') > 1 THROW 51000, 'CPF duplicado: SOEII-068. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06809241167';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'YAGO RICHARD SANTOS PEREIRA',NULL,N'06809241167',N'2.147.859 SSP/DF',CONVERT(datetime,N'2001-03-06',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'YAGO RICHARD SANTOS PEREIRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.147.859 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-03-06',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-068-2',N'FiliacaoTexto: Ana Cristina Batista Santos e André Luiz Pereira');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-068.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-068. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-070: https://drive.google.com/file/d/1uaPN_Ts30WPmAZnK4Shm1zYLiSG9HHMO/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1uaPN_Ts30WPmAZnK4Shm1zYLiSG9HHMO') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-070.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1uaPN_Ts30WPmAZnK4Shm1zYLiSG9HHMO';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 25-08-26 P35 - SOE II - ',0,1,NULL,CONVERT(datetime,N'2026-08-25T04:30:00',126),N'Finalizado',N'145/2026',N'P35',N'ETL:SOE II:DRIVE:1uaPN_Ts30WPmAZnK4Shm1zYLiSG9HHMO',N'Rodovia DF 205, KM 04, 1199, CIPLAN, Chácara 1199, Queima Lençol, ao lado da
Mercearia da Helena, Fercal/DF',N'Rodovia DF 205, KM 04, 1199, CIPLAN, Chácara 1199, Queima Lençol, ao lado da
Mercearia da Helena, Fercal/DF
•',N'https://maps.app.goo.gl/aRw4MVXG6KdJK4sj6',-15.5702610,-47.8441920,N'Importação histórica: SOEII-070. Origem: https://drive.google.com/file/d/1uaPN_Ts30WPmAZnK4Shm1zYLiSG9HHMO/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 25-08-26 P35 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08994047158') > 1 THROW 51000, 'CPF duplicado: SOEII-070. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08994047158';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GUILHERME FERREIRA DA GUIRRA',NULL,N'08994047158',NULL,CONVERT(datetime,N'2005-09-29',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'GUILHERME FERREIRA DA GUIRRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2005-09-29',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-070-1',N'FiliacaoTexto: Sebastiana Ferreira de Santana e Rogério Pereira da Guirra');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-070.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-070. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-071: https://drive.google.com/file/d/1B3b9QLqpLQ5lQSphD0IFZlM2_Dzm56A3/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1B3b9QLqpLQ5lQSphD0IFZlM2_Dzm56A3') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-071.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1B3b9QLqpLQ5lQSphD0IFZlM2_Dzm56A3';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-08-26 P3 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-08-19T05:00:00',126),N'Finalizado',N'137/2026',N'P3',N'ETL:SOE II:DRIVE:1B3b9QLqpLQ5lQSphD0IFZlM2_Dzm56A3',N'QUADRA 5, CONJUNTO 8, CASA 22, SETOR LESTE – ESTRUTURAL/DF',N'QUADRA 5, CONJUNTO 8, CASA 22, SETOR LESTE – ESTRUTURAL/DF
•',N'https://maps.app.goo.gl/xotDXEXW7nqXjHQn8',-15.7827820,-47.9900990,N'Importação histórica: SOEII-071. Origem: https://drive.google.com/file/d/1B3b9QLqpLQ5lQSphD0IFZlM2_Dzm56A3/view
Ressalva da conferência: RG repetido com nomes diferentes em SOEII-071, SOEII-077. Conferir o original.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-08-26 P3 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08049795101') > 1 THROW 51000, 'CPF duplicado: SOEII-071. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08049795101';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DAVID BARROS OLIVEIRA',N'PIPOCA',N'08049795101',N'39197452',CONVERT(datetime,N'2006-02-16',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'DAVID BARROS OLIVEIRA',Nome),Alcunha=COALESCE(N'PIPOCA',Alcunha),RG=COALESCE(N'39197452',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2006-02-16',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-071-1',N'FiliacaoTexto: Edna da Cunha Oliveira e Rafael Barros');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-071.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-071. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-072: https://drive.google.com/file/d/1flFyPpvzWIzGXMTaanVOewa2nYw4zymH/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1flFyPpvzWIzGXMTaanVOewa2nYw4zymH') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-072.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1flFyPpvzWIzGXMTaanVOewa2nYw4zymH';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-08-26 P23 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-08-05T04:30:00',126),N'Finalizado',N'127/2026',N'P23',N'ETL:SOE II:DRIVE:1flFyPpvzWIzGXMTaanVOewa2nYw4zymH',N'SHSN Chácara 34, Conjunto F, Casa 10 – Sol Nascente/DF',N'SHSN Chácara 34, Conjunto F, Casa 10 – Sol Nascente/DF
•',N'https://maps.app.goo.gl/yKuZ57s9hLTqxRUx8',-15.8346960,-48.1353250,N'Importação histórica: SOEII-072. Origem: https://drive.google.com/file/d/1flFyPpvzWIzGXMTaanVOewa2nYw4zymH/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-08-26 P23 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04558112106') > 1 THROW 51000, 'CPF duplicado: SOEII-072. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04558112106';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'SHAIANE FROTA PRACIANO',NULL,N'04558112106',NULL,CONVERT(datetime,N'1990-01-03',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'SHAIANE FROTA PRACIANO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1990-01-03',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-072-1',N'FiliacaoTexto: MARIA DE JESUS MARCELINO FROTA');
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07650195155') > 1 THROW 51000, 'CPF duplicado: SOEII-072. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07650195155';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'CÉSAR VITOR AMINADADE SOUZA',NULL,N'07650195155',NULL,CONVERT(datetime,N'2001-10-01',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'CÉSAR VITOR AMINADADE SOUZA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-10-01',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-072-2',N'FiliacaoTexto: ANTÔNIA PATRICIA SOUZA LEITÃO');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-072.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-072. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-073: https://drive.google.com/file/d/1r2bYtqxCkr2D9WI0XiJSeHQhF3-SzItG/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1r2bYtqxCkr2D9WI0XiJSeHQhF3-SzItG') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-073.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1r2bYtqxCkr2D9WI0XiJSeHQhF3-SzItG';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-06-26 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-06-30T05:00:00',126),N'Finalizado',N'109/2026',N'P8',N'ETL:SOE II:DRIVE:1r2bYtqxCkr2D9WI0XiJSeHQhF3-SzItG',N'26 DE SETEMBRO RUA 05 CHÁCARA 88B CASA 20 - RESIDENCIAL GREEN VILLAGE',N'26 DE SETEMBRO RUA 05 CHÁCARA 88B CASA 20 - RESIDENCIAL GREEN VILLAGE
•',N'https://maps.app.goo.gl/Xng5t1KKrmJPAL5g8',-15.7552930,-48.0159230,N'Importação histórica: SOEII-073. Origem: https://drive.google.com/file/d/1r2bYtqxCkr2D9WI0XiJSeHQhF3-SzItG/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-06-26 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04551769142') > 1 THROW 51000, 'CPF duplicado: SOEII-073. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04551769142';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELIAS LOPES DAMASCENO',NULL,N'04551769142',NULL,CONVERT(datetime,N'1990-08-26',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELIAS LOPES DAMASCENO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1990-08-26',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-073-1',N'FiliacaoTexto: MARTA EDUARDA LOPES');
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03846935123') > 1 THROW 51000, 'CPF duplicado: SOEII-073. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03846935123';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JACIARA LIMA DOS REIS DAMASCENO',NULL,N'03846935123',NULL,CONVERT(datetime,N'1991-11-05',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'JACIARA LIMA DOS REIS DAMASCENO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1991-11-05',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-073-2',N'FiliacaoTexto: FLORISMINA LIMA DOS REIS');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-073.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-073. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-074: https://drive.google.com/file/d/18gIHl1QFZbWh4ylc272QdDQEaRAQKGn0/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:18gIHl1QFZbWh4ylc272QdDQEaRAQKGn0') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-074.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:18gIHl1QFZbWh4ylc272QdDQEaRAQKGn0';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 10-06-26 P16 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-06-10T04:30:00',126),N'Finalizado',N'099/2026',N'P16',N'ETL:SOE II:DRIVE:18gIHl1QFZbWh4ylc272QdDQEaRAQKGn0',N'Quintas do Amanhecer 2, Casa 46-A / 47-A – Planaltina/DF',N'Quintas do Amanhecer 2, Casa 46-A / 47-A – Planaltina/DF
•',N'https://maps.app.goo.gl/fCS2GEmb3JZmC69Q6',-15.6627500,-47.6505570,N'Importação histórica: SOEII-074. Origem: https://drive.google.com/file/d/18gIHl1QFZbWh4ylc272QdDQEaRAQKGn0/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 10-06-26 P16 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'93356439120') > 1 THROW 51000, 'CPF duplicado: SOEII-074. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'93356439120';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELIZANDRO BERNARDES DUTRA',NULL,N'93356439120',NULL,CONVERT(datetime,N'1983-03-08',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELIZANDRO BERNARDES DUTRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1983-03-08',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-074-1',N'FiliacaoTexto: MARIA JOSÉ BERNARDES DUTRA');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-074.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-074. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-075: https://drive.google.com/file/d/1u24iGpgadORpIYZElz12fU4xrynj9YIX/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1u24iGpgadORpIYZElz12fU4xrynj9YIX') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-075.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1u24iGpgadORpIYZElz12fU4xrynj9YIX';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 21-05-26 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-05-21T05:00:00',126),N'Finalizado',N'092/2026',N'P8',N'ETL:SOE II:DRIVE:1u24iGpgadORpIYZElz12fU4xrynj9YIX',N'QUADRA 04 CONJUNTO 08 CASA 51 – SETOR LESTE / ESTRUTURAL/DF',N'QUADRA 04 CONJUNTO 08 CASA 51 – SETOR LESTE / ESTRUTURAL/DF
•',N'https://maps.app.goo.gl/g7KdYQHthbNPt5xy9',-15.7836060,-47.9907660,N'Importação histórica: SOEII-075. Origem: https://drive.google.com/file/d/1u24iGpgadORpIYZElz12fU4xrynj9YIX/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 21-05-26 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08291921156') > 1 THROW 51000, 'CPF duplicado: SOEII-075. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08291921156';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RYAN MARQUES FERREIRA',NULL,N'08291921156',N'4313338',CONVERT(datetime,N'2005-07-04',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RYAN MARQUES FERREIRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'4313338',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2005-07-04',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-075-1',N'FiliacaoTexto: Aline Marques Ferreira e Pai não declarado');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-075.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-075. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-076: https://drive.google.com/file/d/1KpjYnNrEcCpceWY2jhjqKGJ5EEH09MTf/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1KpjYnNrEcCpceWY2jhjqKGJ5EEH09MTf') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-076.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1KpjYnNrEcCpceWY2jhjqKGJ5EEH09MTf';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 13-05-26 DPCA - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-05-13T05:00:00',126),N'Finalizado',N'089/2026',N'DPCA',N'ETL:SOE II:DRIVE:1KpjYnNrEcCpceWY2jhjqKGJ5EEH09MTf',N'COND. MANSÕES BELVEDERE GREEN CJ 30 LT 8, CASA 18, SH ESTRADA DO SOL / DF',N'COND. MANSÕES BELVEDERE GREEN CJ 30 LT 8, CASA 18, SH ESTRADA DO SOL / DF
•',N'https://maps.app.goo.gl/SKwvnYpAoT5cx4tu5',-15.8682190,-47.7438660,N'Importação histórica: SOEII-076. Origem: https://drive.google.com/file/d/1KpjYnNrEcCpceWY2jhjqKGJ5EEH09MTf/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 13-05-26 DPCA - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08705636701') > 1 THROW 51000, 'CPF duplicado: SOEII-076. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08705636701';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JOÃO FELIPE CUNHA PEREIRA',NULL,N'08705636701',N'12.767.679-9',CONVERT(datetime,N'1981-04-16',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'JOÃO FELIPE CUNHA PEREIRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'12.767.679-9',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1981-04-16',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-076-1',N'FiliacaoTexto: JOSÉ DE OLIVEIRA PEREIRA e MARIA CELESTE PEREIRA DA CUNHA');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-076.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-076. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-077: https://drive.google.com/file/d/1iqONWIHedLoEEWhrn5FAuHIGKEjxerz4/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1iqONWIHedLoEEWhrn5FAuHIGKEjxerz4') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-077.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1iqONWIHedLoEEWhrn5FAuHIGKEjxerz4';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 17-04-26 P8 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-04-17T05:15:00',126),N'Finalizado',N'073/2026',N'P8',N'ETL:SOE II:DRIVE:1iqONWIHedLoEEWhrn5FAuHIGKEjxerz4',N'Quadra 5, Conjunto 12, Casa 18 – Setor Leste – Estrutural
NOS DOIS ÚLTIMOS ENDEREÇOS PODE SER ENCONTRADO O SOBRINHO E PARCEIRO DE
PAULO HENRIQUE: MIZAEL GREGÓRIO LIMA, filho de Wandriane Cruz Lima, nascido em
15/08/2009, RG 4634309 SSP/DF, CPF: 100215261',N'Quadra 5, Conjunto 12, Casa 18 – Setor Leste – Estrutural
• 
NOS DOIS ÚLTIMOS ENDEREÇOS PODE SER ENCONTRADO O SOBRINHO E PARCEIRO DE
PAULO HENRIQUE: MIZAEL GREGÓRIO LIMA, filho de Wandriane Cruz Lima, nascido em
15/08/2009, RG 4634309 SSP/DF, CPF: 100215261',N'https://maps.app.goo.gl/sVrPaSKTbaJTb5yu7',-15.7829020,-47.9890220,N'Importação histórica: SOEII-077. Origem: https://drive.google.com/file/d/1iqONWIHedLoEEWhrn5FAuHIGKEjxerz4/view
Ressalva da conferência: RG repetido com nomes diferentes em SOEII-071, SOEII-077. Conferir o original.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 17-04-26 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08433323105') > 1 THROW 51000, 'CPF duplicado: SOEII-077. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08433323105';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PAULO HENRIQUE DE SOUZA RODRIGUES',NULL,N'08433323105',N'39197452',CONVERT(datetime,N'2007-09-08',126),N'Rosângela Marcionilia de Souza',N'Francinaldo Menezes Rodrigues',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'PAULO HENRIQUE DE SOUZA RODRIGUES',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'39197452',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2007-09-08',126),DataNascimento),NomeMae=COALESCE(N'Rosângela Marcionilia de Souza',NomeMae),NomePai=COALESCE(N'Francinaldo Menezes Rodrigues',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-077-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-077.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-077. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-078: https://drive.google.com/file/d/1bYbDrx--W4KLpMVC4eaAbUW51B6TUfPX/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1bYbDrx--W4KLpMVC4eaAbUW51B6TUfPX') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-078.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1bYbDrx--W4KLpMVC4eaAbUW51B6TUfPX';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-04-26 P2 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-04-15T05:00:00',126),N'Finalizado',N'072/2026',N'P2',N'ETL:SOE II:DRIVE:1bYbDrx--W4KLpMVC4eaAbUW51B6TUfPX',N'SETOR TRADICIONAL, QUADRA 178, CASA 15A, PLANALTINA/DF.',N'SETOR TRADICIONAL, QUADRA 178, CASA 15A, PLANALTINA/DF.
•',N'https://maps.app.goo.gl/wdKopp6xFHWfeSCP8',-15.6151080,-47.6622410,N'Importação histórica: SOEII-078. Origem: https://drive.google.com/file/d/1bYbDrx--W4KLpMVC4eaAbUW51B6TUfPX/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-04-26 P2 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04875007175') > 1 THROW 51000, 'CPF duplicado: SOEII-078. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04875007175';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELOI FEITOZA DE SOUZA',NULL,N'04875007175',NULL,CONVERT(datetime,N'1997-06-05',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELOI FEITOZA DE SOUZA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1997-06-05',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-078-1',N'FiliacaoTexto: Maria Luiza Feitoza');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-078.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-078. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-079: https://drive.google.com/file/d/1Al43ENr73skdstxa3E7izNiN7P3yP1Dj/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Al43ENr73skdstxa3E7izNiN7P3yP1Dj') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-079.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1Al43ENr73skdstxa3E7izNiN7P3yP1Dj';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 07-04-26 CORD - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-04-07T05:00:00',126),N'Finalizado',N'067/2026',N'CORD',N'ETL:SOE II:DRIVE:1Al43ENr73skdstxa3E7izNiN7P3yP1Dj',N'ASSENTAMENTO 26 DE SETEMBRO, RUA 6/4 CHÁCARA 110 LOTE 8 – CONDOMÍNIO CANAÃ.',N'ASSENTAMENTO 26 DE SETEMBRO, RUA 6/4 CHÁCARA 110 LOTE 8 – CONDOMÍNIO CANAÃ.
•',N'https://maps.app.goo.gl/VFSk5oFMTF5enhJS7',-15.7692380,-48.0134270,N'Importação histórica: SOEII-079. Origem: https://drive.google.com/file/d/1Al43ENr73skdstxa3E7izNiN7P3yP1Dj/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 07-04-26 CORD - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02974893139') > 1 THROW 51000, 'CPF duplicado: SOEII-079. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02974893139';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JOSÉ RENAN FERREIRA DE FARIAS',NULL,N'02974893139',N'2.544.396 SSP/DF',CONVERT(datetime,N'1989-11-18',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'JOSÉ RENAN FERREIRA DE FARIAS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.544.396 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1989-11-18',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-079-1',N'FiliacaoTexto: Maria de Fátima Ferreira e José Manoel de Farias');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-079.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-079. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-080: https://drive.google.com/file/d/166_3TKNacUjZ4INxPaBf9KjYIJFqkP-j/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:166_3TKNacUjZ4INxPaBf9KjYIJFqkP-j') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-080.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:166_3TKNacUjZ4INxPaBf9KjYIJFqkP-j';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-03-26 P30 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-03-26T05:30:00',126),N'Finalizado',N'058/2026',N'P30',N'ETL:SOE II:DRIVE:166_3TKNacUjZ4INxPaBf9KjYIJFqkP-j',N'QUADRA 101 CONJUNTO 06 CASA 07 – SÃO SEBASTIÃO/DF',N'QUADRA 101 CONJUNTO 06 CASA 07 – SÃO SEBASTIÃO/DF
•',N'https://maps.app.goo.gl/NFpCaiCwAKqjRfNi9',-15.9015040,-47.7751440,N'Importação histórica: SOEII-080. Origem: https://drive.google.com/file/d/166_3TKNacUjZ4INxPaBf9KjYIJFqkP-j/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-03-26 P30 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02296423140') > 1 THROW 51000, 'CPF duplicado: SOEII-080. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02296423140';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'HEIGO HENRIQUE REIS CARVALHO',NULL,N'02296423140',N'2560857 SSP/DF',CONVERT(datetime,N'1987-02-18',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'HEIGO HENRIQUE REIS CARVALHO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2560857 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1987-02-18',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-080-1',N'FiliacaoTexto: Maria Rita Luiz Carvalho e Orcino Dos Reis Carvalho');
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-080.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-080. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-081: https://drive.google.com/file/d/19GQUDD6lMpfHZopFDFr1rRs4w9kaigOa/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:19GQUDD6lMpfHZopFDFr1rRs4w9kaigOa') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-081.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:19GQUDD6lMpfHZopFDFr1rRs4w9kaigOa';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-03-26 CORD - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-03-19T04:30:00',126),N'Finalizado',N'054/2026',N'CORD',N'ETL:SOE II:DRIVE:19GQUDD6lMpfHZopFDFr1rRs4w9kaigOa',N'CONDOMÍNIO VIVENDAS BELA VISTA, MÓDULO E, CASA 10, GRANDE COLORADO/DF',N'CONDOMÍNIO VIVENDAS BELA VISTA, MÓDULO E, CASA 10, GRANDE COLORADO/DF
•',N'https://maps.app.goo.gl/2qUvp2DtY4aZVPok9',-15.6560160,-47.8577530,N'Importação histórica: SOEII-081. Origem: https://drive.google.com/file/d/19GQUDD6lMpfHZopFDFr1rRs4w9kaigOa/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-03-26 CORD - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70725157127') > 1 THROW 51000, 'CPF duplicado: SOEII-081. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70725157127';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'IAGO AMORIM ALMEIDA',NULL,N'70725157127',N'3468545 SSP/DF',CONVERT(datetime,N'2004-01-04',126),N'Cristine Amorim de Souza',N'Tiago Pereira Almeida',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'IAGO AMORIM ALMEIDA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3468545 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2004-01-04',126),DataNascimento),NomeMae=COALESCE(N'Cristine Amorim de Souza',NomeMae),NomePai=COALESCE(N'Tiago Pereira Almeida',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-081-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-081.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-081. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-082: https://drive.google.com/file/d/1m0OnubZTE-n6cTaQA6UWgY4vovnpevqv/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1m0OnubZTE-n6cTaQA6UWgY4vovnpevqv') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-082.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1m0OnubZTE-n6cTaQA6UWgY4vovnpevqv';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 12-03-26 P5 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-03-12T04:30:00',126),N'Finalizado',N'045/2026',N'P5',N'ETL:SOE II:DRIVE:1m0OnubZTE-n6cTaQA6UWgY4vovnpevqv',N'QR 425, CONJUNTO 4, LOTE 5, SAMAMBAIA/DF',N'QR 425, CONJUNTO 4, LOTE 5, SAMAMBAIA/DF
•',N'https://maps.app.goo.gl/SKqKh1WFPLMVh7Pf6',-15.8882120,-48.1280080,N'Importação histórica: SOEII-082. Origem: https://drive.google.com/file/d/1m0OnubZTE-n6cTaQA6UWgY4vovnpevqv/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 12-03-26 P5 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04656886165') > 1 THROW 51000, 'CPF duplicado: SOEII-082. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04656886165';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'THIAGO PEREIRA DE OLIVEIRA',NULL,N'04656886165',N'3069919 SSP/DF',CONVERT(datetime,N'1998-12-29',126),N'Graziela Silva Pereira',N'Robson de Oliveira',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'THIAGO PEREIRA DE OLIVEIRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3069919 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1998-12-29',126),DataNascimento),NomeMae=COALESCE(N'Graziela Silva Pereira',NomeMae),NomePai=COALESCE(N'Robson de Oliveira',NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-082-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-082.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-082. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-083: https://drive.google.com/file/d/18p8bi-tUbSvPRLm_gaPP-ZKXKWRI7r3j/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:18p8bi-tUbSvPRLm_gaPP-ZKXKWRI7r3j') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-083.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:18p8bi-tUbSvPRLm_gaPP-ZKXKWRI7r3j';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 06-03-26 P30 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-03-06T04:15:00',126),N'Finalizado',N'043/2026',N'P30',N'ETL:SOE II:DRIVE:18p8bi-tUbSvPRLm_gaPP-ZKXKWRI7r3j',N'Rua Araguaia GA5, Condomínio Gran Acróples II, Bloco 55, Apto 101, Jardim Flamboyant,
Luziânia/GO',N'Rua Araguaia GA5, Condomínio Gran Acróples II, Bloco 55, Apto 101, Jardim Flamboyant,
Luziânia/GO
•',N'https://maps.app.goo.gl/v6XTtxJAhPaVJe146',-16.1195556,-47.9602778,N'Importação histórica: SOEII-083. Origem: https://drive.google.com/file/d/18p8bi-tUbSvPRLm_gaPP-ZKXKWRI7r3j/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 06-03-26 P30 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'11112729488') > 1 THROW 51000, 'CPF duplicado: SOEII-083. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'11112729488';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MATEUS GERMANO AZEVEDO OLIVEIRA',N'RN',N'11112729488',NULL,CONVERT(datetime,N'1997-04-06',126),N'Maria das Graças de Oliveira de Souza',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'MATEUS GERMANO AZEVEDO OLIVEIRA',Nome),Alcunha=COALESCE(N'RN',Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1997-04-06',126),DataNascimento),NomeMae=COALESCE(N'Maria das Graças de Oliveira de Souza',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-083-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-083.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-083. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-084: https://drive.google.com/file/d/1L0G7660c4CwnWraqrPYLzsp0gv-H2pQO/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1L0G7660c4CwnWraqrPYLzsp0gv-H2pQO') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-084.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1L0G7660c4CwnWraqrPYLzsp0gv-H2pQO';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-02-26 P35 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-02-26T05:00:00',126),N'Finalizado',N'035/2026',N'P35',N'ETL:SOE II:DRIVE:1L0G7660c4CwnWraqrPYLzsp0gv-H2pQO',N'AR 19 CONJ. 01 CASA 20 - SOBRADINHO II',N'AR 19 CONJ. 01 CASA 20 - SOBRADINHO II
•',N'https://maps.app.goo.gl/8sU7ca4JKeS2rvg27',-15.6441550,-47.8182740,N'Importação histórica: SOEII-084. Origem: https://drive.google.com/file/d/1L0G7660c4CwnWraqrPYLzsp0gv-H2pQO/view
Ressalva da conferência: RG repetido com nomes diferentes em SOEII-067, SOEII-084, SOEII-087. Conferir o original.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-02-26 P35 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DIEGO CAMPOS NEGRÃO',NULL,NULL,N'2011454 SSP/DF',CONVERT(datetime,N'2001-05-28',126),N'Maria de Fátima Moura Campos',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-084-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-084.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-084. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-085: https://drive.google.com/file/d/1A92WzOxlk-wnrkSOFz4mSDIp1OwSOSWb/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1A92WzOxlk-wnrkSOFz4mSDIp1OwSOSWb') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-085.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1A92WzOxlk-wnrkSOFz4mSDIp1OwSOSWb';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 29-01-26 P26 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-01-29T05:00:00',126),N'Finalizado',N'014/2026',N'P26',N'ETL:SOE II:DRIVE:1A92WzOxlk-wnrkSOFz4mSDIp1OwSOSWb',N'QUADRA 101, CONJ 3, TORRE 2, APARTAMENTO 1506, CONDOMÍNIO VIVA SAMAMBAIA-DF',N'QUADRA 101, CONJ 3, TORRE 2, APARTAMENTO 1506, CONDOMÍNIO VIVA SAMAMBAIA-DF
•',N'https://maps.app.goo.gl/Qy5UgGcx7aYh3uiR7',-15.8778460,-48.0916150,N'Importação histórica: SOEII-085. Origem: https://drive.google.com/file/d/1A92WzOxlk-wnrkSOFz4mSDIp1OwSOSWb/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 29-01-26 P26 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'97143308153') > 1 THROW 51000, 'CPF duplicado: SOEII-085. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'97143308153';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'EDER GERALDO MACHADO',NULL,N'97143308153',NULL,CONVERT(datetime,N'1982-06-19',126),N'Dalvany Sebastiana Machado',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'EDER GERALDO MACHADO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1982-06-19',126),DataNascimento),NomeMae=COALESCE(N'Dalvany Sebastiana Machado',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-085-1',NULL);
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02498568166') > 1 THROW 51000, 'CPF duplicado: SOEII-085. Revisar antes da carga.', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'02498568166';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RODRIGO GOMES LISBOA',NULL,N'02498568166',NULL,CONVERT(datetime,N'1991-05-16',126),N'Cristina Gomes de Lima',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RODRIGO GOMES LISBOA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1991-05-16',126),DataNascimento),NomeMae=COALESCE(N'Cristina Gomes de Lima',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-085-2',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-085.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-085. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-086: https://drive.google.com/file/d/1KxOoVLOtZ9eZfBqrxliDL3Aj1F05Ihdz/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1KxOoVLOtZ9eZfBqrxliDL3Aj1F05Ihdz') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-086.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1KxOoVLOtZ9eZfBqrxliDL3Aj1F05Ihdz';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 16-01-26 P8 - SOE II - ',1,0,NULL,CONVERT(datetime,N'2026-01-16T05:00:00',126),N'Finalizado',N'009/2026',N'P8',N'ETL:SOE II:DRIVE:1KxOoVLOtZ9eZfBqrxliDL3Aj1F05Ihdz',N'QUADRA 25 LOTE 31 SANTA LUZIA, ESTRUTURAL/DF',N'QUADRA 25 LOTE 31 SANTA LUZIA, ESTRUTURAL/DF
•',N'https://maps.app.goo.gl/zhcwzLZaJ3ezPKrg8',-15.7777640,-47.9910900,N'Importação histórica: SOEII-086. Origem: https://drive.google.com/file/d/1KxOoVLOtZ9eZfBqrxliDL3Aj1F05Ihdz/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 16-01-26 P8 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JULIANO OLIVEIRA BUENO',NULL,NULL,N'4247486 SSP/DF',CONVERT(datetime,N'2005-12-25',126),N'Mariana Bueno Tavares',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-086-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-086.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-086. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;

-- SOEII-087: https://drive.google.com/file/d/1ptVh3SLHwjHw7kHp2Z_FVdVhb74HMydr/view
SET @P=NULL;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOE II';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'577642';
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ptVh3SLHwjHw7kHp2Z_FVdVhb74HMydr') > 1
    THROW 51000, 'Origem ETL duplicada: SOEII-087.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOE II:DRIVE:1ptVh3SLHwjHw7kHp2Z_FVdVhb74HMydr';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-01-26 P24 - SOE II - ',1,1,NULL,CONVERT(datetime,N'2026-01-15T05:00:00',126),N'Finalizado',N'005/2026',N'P24',N'ETL:SOE II:DRIVE:1ptVh3SLHwjHw7kHp2Z_FVdVhb74HMydr',N'CONDOMÍNIO PORTO RICO SHR 2ª ETAPA QUADRA K CASA 09, SANTA MARIA/DF',N'CONDOMÍNIO PORTO RICO SHR 2ª ETAPA QUADRA K CASA 09, SANTA MARIA/DF
•',N'https://maps.app.goo.gl/2z1sRs6fq2Hmoa9m6',-16.0399780,-48.0200410,N'Importação histórica: SOEII-087. Origem: https://drive.google.com/file/d/1ptVh3SLHwjHw7kHp2Z_FVdVhb74HMydr/view
Ressalva da conferência: RG repetido com nomes diferentes em SOEII-067, SOEII-084, SOEII-087. Conferir o original.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-01-26 P24 - SOE II - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELISETE SILVIA DE SOUZA',NULL,NULL,N'2011454 SSP/DF',CONVERT(datetime,N'1982-02-16',126),N'Adina Aparecida de Souza',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P AND AlvoID=@A) INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'SOEII-087-1',NULL);
END
ELSE
BEGIN
    -- Não reinsere alvos nem sobrescreve endereço/dados editados após a importação anterior.
    IF EXISTS (SELECT 1 FROM dbo.Planejamento WHERE ID=@P AND SecaoID<>@Secao)
        THROW 51000, 'Seção histórica divergente na origem já importada: SOEII-087.', 1;
    IF NOT EXISTS (SELECT 1 FROM dbo.PlanejamentoAlvo WHERE PlanejamentoID=@P)
        THROW 51000, 'Planejamento importado sem alvo: SOEII-087. Revisar antes de finalizar.', 1;
    UPDATE dbo.Planejamento SET Situacao=N'Finalizado',DataHoraAtualizacao=@Agora,AtualizadoPorOperadorID=@Criador
    WHERE ID=@P AND Situacao<>N'Finalizado';
END;");
        }
        public override void Down()
        {
            throw new NotSupportedException("Carga histórica: reversão exige revisão dos vínculos compartilhados e restauração dos dados anteriores.");
        }
    }
}
