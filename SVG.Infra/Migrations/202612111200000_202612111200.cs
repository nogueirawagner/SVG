namespace SVG.Infra.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    public partial class _202612111200 : DbMigration
    {
        public override void Up()
        {
            // Fonte conferida SHA256: b8c4c5ad82873de40ddd11249f6e019bd2d6a7e33f1e91f1a6fc57781c51d2eb
            // 36 planejamentos / 45 vínculos. Sem conexão ao banco durante a geração.
            Sql(@"SET XACT_ABORT ON;
DECLARE @Secao int, @Criador int, @P int, @A int, @Agora datetime = GETUTCDATE(), @Lock int;
EXEC @Lock = sys.sp_getapplock @Resource=N'ETL.Planejamentos.SOR', @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=10000;
IF @Lock < 0 THROW 51000, 'Não foi possível bloquear a carga ETL.', 1;
IF (SELECT COUNT(*) FROM dbo.Sessao WHERE Nome=N'SOR') <> 1 THROW 51000, 'Seção SOR ausente ou ambígua.', 1;
IF (SELECT COUNT(*) FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215') <> 1 THROW 51000, 'Matrícula 17213215 ausente ou ambígua.', 1;
SELECT @Secao=ID FROM dbo.Sessao WHERE Nome=N'SOR';
SELECT @Criador=ID FROM dbo.Operador WHERE REPLACE(REPLACE(REPLACE(Matricula,'.',''),'-',''),' ','')=N'17213215';


-- D014: https://drive.google.com/file/d/1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn') > 1
    THROW 51000, 'Origem ETL duplicada: D014.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-11-26 CORPATRI - SOR - ',1,0,N'0711570-50.2026.8.07.0004',CONVERT(datetime,N'2026-11-19T05:00:00',126),N'Finalizado',N'205/2026',N'CORPATRI',N'ETL:SOR:DRIVE:1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn',N'SRIA I, QI 22 CONJUNTO R, CASA 34, GUARÁ/DF',N'SRIA I, QI 22 CONJUNTO R, CASA 34, GUARÁ/DF',N'https://maps.app.goo.gl/BE1QZBFw4mi6smax8',-15.8254469,-47.9870916,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1E7-EPgzTCwKIa6P0kMLQLQqryvmw2Hdn/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-11-26 CORPATRI - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'SÉRGIO MACIEL PINHEIRO',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D014-1',NULL);
END;

-- D004: https://drive.google.com/file/d/1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG') > 1
    THROW 51000, 'Origem ETL duplicada: D004.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 24-07-25 CORD - SOR - ',1,1,NULL,CONVERT(datetime,N'2025-07-24T03:50:00',126),N'Finalizado',N'146/2025',N'CORD',N'ETL:SOR:DRIVE:1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG',N'Rua da esperança quadra 01 lote 11 casa 44 - Condomínio Michelino - VALPARAÍSO
DE GOIÁS-GO',N'Rua da esperança quadra 01 lote 11 casa 44 - Condomínio Michelino - VALPARAÍSO
DE GOIÁS-GO',N'https://maps.app.goo.gl/DrqxQkbtQFF97ePL6',-16.1181909,-47.9924228,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1KmyBYbSVoDK2UeoonKkQl9fa1uA2O0NG/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 24-07-25 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00095725113') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D004).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00095725113';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PEDRO HENRIQUE DA SILVA SALES',N'CABRON',N'00095725113',N'2302011 SSP/DF',CONVERT(datetime,N'1985-01-18',126),N'Cleonice da Silva Sales',N'Deusvan Sales da Costa',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'PEDRO HENRIQUE DA SILVA SALES',Nome),Alcunha=COALESCE(N'CABRON',Alcunha),RG=COALESCE(N'2302011 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1985-01-18',126),DataNascimento),NomeMae=COALESCE(N'Cleonice da Silva Sales',NomeMae),NomePai=COALESCE(N'Deusvan Sales da Costa',NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D004-1',NULL);
END;

-- D006: https://drive.google.com/file/d/1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G') > 1
    THROW 51000, 'Origem ETL duplicada: D006.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-04-25 CORD - SOR - ',1,0,NULL,CONVERT(datetime,N'2025-04-30T05:00:00',126),N'Finalizado',N'000/2025',N'CORD',N'ETL:SOR:DRIVE:1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G',N'QNM 21, conjunto L, casa 17 – Ceilândia/DF',N'QNM 21, conjunto L, casa 17 – Ceilândia/DF',N'https://maps.app.goo.gl/HGqN23BcnizKjGML6',-15.8246647,-48.0955666,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1zVYq3Brwfzx1CeQIAMmlojQ3-hfbbo_G/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-04-25 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D006-1',NULL);
END;

-- D011: https://drive.google.com/file/d/1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx') > 1
    THROW 51000, 'Origem ETL duplicada: D011.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-09-24 CORD - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-09-05T04:30:00',126),N'Finalizado',N'231/2024',N'CORD',N'ETL:SOR:DRIVE:1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx',N'QNN 18, Conjunto B, Casa 41, Ceilândia/DF',N'QNN 18, Conjunto B, Casa 41, Ceilândia/DF',N'https://maps.app.goo.gl/dmdAiuTN84aMp1v77',-15.8250833,-48.1144167,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1GRi_6BGoftjACcJl-mv__o-ipUmpIqNx/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-09-24 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GABRIEL HENRIQUE ALVES DUQUE',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D011-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'LUIZ MIGUEL ALVES MARQUES',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D011-2',NULL);
END;

-- D008: https://drive.google.com/file/d/1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o') > 1
    THROW 51000, 'Origem ETL duplicada: D008.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-08-23 CORD - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-08-15T05:00:00',126),N'Finalizado',N'206/2023',N'CORD',N'ETL:SOR:DRIVE:1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o',N'Chácara 46, lote 18 – A, Colônia Agrícola Samambaia',N'Chácara 46, lote 18 – A, Colônia Agrícola Samambaia',N'https://goo.gl/maps/NnxDLhYS8FCsPhp46',-15.8190711,-48.0305517,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1YeEA7s79qeL7ozMiioc1xl9ZyHEG9I1o/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-08-23 CORD - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'GUILHERME BATISTA RODRIGUES CARDOSO',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D008-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RUTH ALVES GARCIA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D008-2',NULL);
END;

-- D017: https://drive.google.com/file/d/1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v') > 1
    THROW 51000, 'Origem ETL duplicada: D017.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-11-23 DECOR - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-11-28T04:00:00',126),N'Finalizado',N'316/2023',N'DECOR',N'ETL:SOR:DRIVE:1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v',N'AV FLORIANO PEIXOTO, QD 69-A LT FP 24 A, SETOR TRADICIONAL, PLANALTINA/DF.',N'AV FLORIANO PEIXOTO, QD 69-A LT FP 24 A, SETOR TRADICIONAL, PLANALTINA/DF.',N'https://maps.app.goo.gl/PwWXTouzVFinNUF1A',-15.6250556,-47.6598056,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1QqSljaTVld1mDL1c8NY6t--lW7Cqfm4v/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-11-23 DECOR - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00441288197') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D017).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'00441288197';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'THIAGO DA SILVA RODRIGUES',NULL,N'00441288197',N'2378570 SSP/DF',CONVERT(datetime,N'1984-11-01',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'THIAGO DA SILVA RODRIGUES',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2378570 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1984-11-01',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D017-1',N'Filiação conforme documento: PEDRO JAIME RODRIGUES DE ALMEIDA; ANA LUIZA CONCEICAO DA SILVA');
END;

-- D019: https://drive.google.com/file/d/1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr') > 1
    THROW 51000, 'Origem ETL duplicada: D019.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 18-05-23 DECOR - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-05-18T05:00:00',126),N'Finalizado',N'123/2023',N'DECOR',N'ETL:SOR:DRIVE:1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr',N'QND 02, Lote 10, Taguatinga - DF',N'QND 02, Lote 10, Taguatinga - DF',N'https://goo.gl/maps/hWSGV5AfUB7GQc1o6?coh=178572&entry=tt',-15.8145556,-48.0635833,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1FCnGvQywk1F5WG6OXB3DOxXoPNgzqDzr/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 18-05-23 DECOR - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'HUGO LEONARDO GONZALLES LOPES',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D019-1',NULL);
END;

-- D022: https://drive.google.com/file/d/1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA') > 1
    THROW 51000, 'Origem ETL duplicada: D022.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-07-23 DPCA - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-07-26T04:00:00',126),N'Finalizado',N'192/2023',N'DPCA',N'ETL:SOR:DRIVE:1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA',N'Quadra 02, conj. D, casa 12, Condomínio Vencedor, Sol Nascente/DF',N'Quadra 02, conj. D, casa 12, Condomínio Vencedor, Sol Nascente/DF',N'https://goo.gl/maps/EyZsQTcjrdVQhZsU6',-15.8118889,-48.1437500,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1HVgHbOrIJZxFzVCR9GkXoXkkGLixIOOA/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-07-23 DPCA - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MAYKSSON MILLER CANTANHÊDE SILVA',NULL,NULL,N'3028337',CONVERT(datetime,N'1993-08-31',126),N'Antonia Maria Cantanhêde Reis',N'Marcos Antônio da Silva',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D022-1',NULL);
END;

-- D087: https://drive.google.com/file/d/1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg') > 1
    THROW 51000, 'Origem ETL duplicada: D087.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 29-08-22 P38 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-08-29T03:50:00',126),N'Finalizado',N'000/2022',N'P38',N'ETL:SOR:DRIVE:1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg',N'QCS 202, cj N, ""CASA DA ESQUINA"", SHSN.',N'QCS 202, cj N, ""CASA DA ESQUINA"", SHSN.',N'https://goo.gl/maps/syoEr5gbwkT9dwV29',-15.8250556,-48.1317778,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1jR-nICNlCBdwN7VtUgwpzJLQ2Tgh09Pg/view
MBA não informado no documento; indicador não marcado.
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 29-08-22 P38 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'90899970591') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D087).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'90899970591';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Arlan Cotrim dos Santos',NULL,N'90899970591',N'4.272.793 DF',CONVERT(datetime,N'1976-02-28',126),N'Vera Alice Cotrim dos Santos',N'Sidney Mascarenhas dos Santos',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Arlan Cotrim dos Santos',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'4.272.793 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1976-02-28',126),DataNascimento),NomeMae=COALESCE(N'Vera Alice Cotrim dos Santos',NomeMae),NomePai=COALESCE(N'Sidney Mascarenhas dos Santos',NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D087-1',NULL);
END;

-- D085: https://drive.google.com/file/d/1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL') > 1
    THROW 51000, 'Origem ETL duplicada: D085.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-07-22 P38 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-07-08T04:00:00',126),N'Finalizado',N'000/2022',N'P38',N'ETL:SOR:DRIVE:1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL',N'QR 619 cj. 5 casa 21 – Samambaia Sul.',N'QR 619 cj. 5 casa 21 – Samambaia Sul.',N'https://goo.gl/maps/pA2g5cbiHEpuXWge9',-15.8787222,-48.1236944,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1V_D0RNnPzO1yO1gdITJA6r7-vKPLqPaL/view
MBA não informado no documento; indicador não marcado.
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-07-22 P38 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Charles Wilker da Silva Moreira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D085-1',NULL);
END;

-- D080: https://drive.google.com/file/d/1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu') > 1
    THROW 51000, 'Origem ETL duplicada: D080.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 28-10-26 P33 - SOR - ',0,1,NULL,CONVERT(datetime,N'2026-10-28T04:30:00',126),N'Finalizado',N'000/2026',N'P33',N'ETL:SOR:DRIVE:1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu',N'QR 303, Conjunto F, Lote 6, Santa Maria/DF',N'QR 303, Conjunto F, Lote 6, Santa Maria/DF',N'https://maps.app.goo.gl/U2eM3evLgPqs3sGE9',-16.0365596,-48.0293822,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1Pj0AfRzLi3_DzSLEMIU67R7CRdWB-DCu/view
Número MP: 0765191-05.2025.8.07.0001.01.0002-26',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 28-10-26 P33 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08100058164') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D080).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08100058164';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'NAYARA PEREIRA NETO',NULL,N'08100058164',NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'NAYARA PEREIRA NETO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(NULL,DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D080-1',NULL);
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04423486148') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D080).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'04423486148';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RODRIGO ALVES LIMA',N'PIVETE',N'04423486148',NULL,CONVERT(datetime,N'2002-04-05',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RODRIGO ALVES LIMA',Nome),Alcunha=COALESCE(N'PIVETE',Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2002-04-05',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D080-2',NULL);
END;

-- D044: https://drive.google.com/file/d/1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9') > 1
    THROW 51000, 'Origem ETL duplicada: D044.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 19-09-24 P18 - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-09-19T04:00:00',126),N'Finalizado',N'248/2024',N'P18',N'ETL:SOR:DRIVE:1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9',N'Rua 19, Chácara 310, casa 08, Vila São José, Vicente Pires/DF.',N'Rua 19, Chácara 310, casa 08, Vila São José, Vicente Pires/DF.',N'https://maps.app.goo.gl/aiwPBzd4dRPv35LG7',-15.8044444,-48.0526111,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1qvxavDlPY8JRwcdBi3Zoahtyt1M0xuK9/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 19-09-24 P18 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'DANIEL PEREIRA DA SILVA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D044-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ROBERT CAUAN CORTES PEREIRA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D044-2',NULL);
END;

-- D042: https://drive.google.com/file/d/1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd') > 1
    THROW 51000, 'Origem ETL duplicada: D042.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 20-12-23 P18 - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-12-20T05:00:00',126),N'Finalizado',N'347/2023',N'P18',N'ETL:SOR:DRIVE:1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd',N'Chácara Nossa Senhora Aparecida, nº 9, bairro Capão da Onça, Gleba 05, Brazlândia/DF.
(Conferir no mandado)',N'Chácara Nossa Senhora Aparecida, nº 9, bairro Capão da Onça, Gleba 05, Brazlândia/DF.
(Conferir no mandado)',N'https://maps.app.goo.gl/TgcWJSKuQGWUnCRs8',-15.6457778,-48.1888889,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1MvDHDoi7QzQQjHadIY0c2CTIrzaYeCbd/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 20-12-23 P18 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Ronaldo de Oliveira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D042-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Pedro Henrique Viegas de Oliveira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D042-2',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Paulo Vitor Viegas de Oliveira',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D042-3',NULL);
END;

-- D083: https://drive.google.com/file/d/1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i') > 1
    THROW 51000, 'Origem ETL duplicada: D083.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 21-01-22 P35 - SOR - ',1,1,NULL,CONVERT(datetime,N'2022-01-21T03:25:00',126),N'Finalizado',N'000/2022',N'P35',N'ETL:SOR:DRIVE:1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i',N'Qd. 57, Lt. 03, Jardim Palmeiras, Planaltina/GO',N'Qd. 57, Lt. 03, Jardim Palmeiras, Planaltina/GO',N'https://goo.gl/maps/btRbCNtBgrT2Jmff6',-15.4755833,-47.5832778,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1traQTxSiwOmf-e6ykOImlqs4qH9v2P6i/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 21-01-22 P35 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Eliel Couto Franco',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D083-1',NULL);
END;

-- D071: https://drive.google.com/file/d/1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY') > 1
    THROW 51000, 'Origem ETL duplicada: D071.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 22-05-24 P27 - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-05-22T05:30:00',126),N'Finalizado',N'130/2024',N'P27',N'ETL:SOR:DRIVE:1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY',N'Quadra 508, Conjunto 14, Casa 33 – Recanto das Emas.',N'Quadra 508, Conjunto 14, Casa 33 – Recanto das Emas.',N'https://maps.app.goo.gl/67Dj3vT5CKoehofa8',-15.9253056,-48.0993611,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1-C_FYi4b0igBk0FFjOwqy1fwnzuhFKlY/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 22-05-24 P27 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Erick Ricardo',N'BUGAI',NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D071-1',NULL);
END;

-- D061: https://drive.google.com/file/d/1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q') > 1
    THROW 51000, 'Origem ETL duplicada: D061.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 23-10-26 P26 - SOR - ',1,0,N'Processo n.º 0733634-97.2025.8.07.0001',CONVERT(datetime,N'2026-10-23T04:30:00',126),N'Finalizado',N'000/2026',N'P26',N'ETL:SOR:DRIVE:1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q',N'QR 827, Chácara Morro do Sabão (coord. -15.8848787107737, -48.140549366986114), Samambaia DF',N'QR 827, Chácara Morro do Sabão (coord. -15.8848787107737, -48.140549366986114), Samambaia DF',N'https://maps.app.goo.gl/QZbcSHEGpiCYnJmT6',-15.8848889,-48.1405556,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1kXnO1XKUIjMLxXXGPKBb_OXF08B-fy1q/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 23-10-26 P26 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JAIRO SOARES SANTANA NETO',NULL,NULL,NULL,CONVERT(datetime,N'1996-08-02',126),N'PATRICIA PIRES BRASIL',N'ELIAS DE SOUZA SANTANA',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D061-1',NULL);
END;

-- D064: https://drive.google.com/file/d/1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ') > 1
    THROW 51000, 'Origem ETL duplicada: D064.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 29-01-25 P26 - SOR - ',1,0,NULL,CONVERT(datetime,N'2025-01-29T05:10:00',126),N'Finalizado',N'000/2025',N'P26',N'ETL:SOR:DRIVE:1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ',N'QR 803, Conjunto 11, Casa 08, Recanto das Emas - DF',N'QR 803, Conjunto 11, Casa 08, Recanto das Emas - DF',N'https://maps.app.goo.gl/hSkCyX6HFGDfgKqQ9',-15.9233933,-48.0555969,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1r7SJbuti7oRBNEEGedtIKjfgHkDYBshJ/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 29-01-25 P26 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'WILLIAM SILVA MIRANDA',N'CHUCHU',NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D064-1',NULL);
END;

-- D063: https://drive.google.com/file/d/1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w') > 1
    THROW 51000, 'Origem ETL duplicada: D063.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 09-06-24 P26 - SOR - ',1,0,NULL,CONVERT(datetime,N'2024-06-09T05:30:00',126),N'Finalizado',N'216/2024',N'P26',N'ETL:SOR:DRIVE:1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w',N'QR 211, conjunto 4, lote 07, Samambaia Norte/DF',N'QR 211, conjunto 4, lote 07, Samambaia Norte/DF',N'https://maps.app.goo.gl/TByVJRdMFWcz45ci9',-15.8811937,-48.1058458,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1_0hzNbH3ohV9GYNc40i7wh2opvEY2d9w/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 09-06-24 P26 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07305091170') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D063).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07305091170';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ANDRE CHRISTIAN ALVES DA SILVA',NULL,N'07305091170',N'3728371 SSP/DF',CONVERT(datetime,N'2001-04-07',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ANDRE CHRISTIAN ALVES DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3728371 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-04-07',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D063-1',N'Filiação conforme documento: Carla Alves da Silva e José Damião da Silva');
END;

-- D047: https://drive.google.com/file/d/1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv') > 1
    THROW 51000, 'Origem ETL duplicada: D047.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-06-22 P19 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-06-30T03:30:00',126),N'Finalizado',N'000/2022',N'P19',N'ETL:SOR:DRIVE:1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv',N'Rua Amazonas; QD 26, lote 24/18 - Chácara Araguaia.',N'Rua Amazonas; QD 26, lote 24/18 - Chácara Araguaia.',N'https://goo.gl/maps/X5WNJPe6M1ZjFsyL6',-16.0975000,-48.0337500,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1VUpT19zocPnYs30KjUkXhhYXpt3ITNAv/view
MBA não informado no documento; indicador não marcado.
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-06-22 P19 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'17016311805') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D047).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'17016311805';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Jonilson Santana de Oliveira',NULL,N'17016311805',N'2.373.040 DF',CONVERT(datetime,N'1973-09-20',126),N'Neliene Santana de Oliveira',N'João Cirilo de Oliveira',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Jonilson Santana de Oliveira',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.373.040 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1973-09-20',126),DataNascimento),NomeMae=COALESCE(N'Neliene Santana de Oliveira',NomeMae),NomePai=COALESCE(N'João Cirilo de Oliveira',NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D047-1',NULL);
END;

-- D038: https://drive.google.com/file/d/1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS') > 1
    THROW 51000, 'Origem ETL duplicada: D038.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 26-04-22 P16 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-04-26T03:30:00',126),N'Finalizado',N'000/2022',N'P16',N'ETL:SOR:DRIVE:1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS',N'RESIDENCIAL NOVA ESPERANÇA, MÓDULO M, CASA 16 – PLANALTINA/DF.',N'RESIDENCIAL NOVA ESPERANÇA, MÓDULO M, CASA 16 – PLANALTINA/DF.',N'https://goo.gl/maps/ChG7CfYAE4H19YGe6',-15.6062778,-47.6822222,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1fhTKnnl4pANgMatMFGmmYgzD2NOFbCYS/view
MBA não informado no documento; indicador não marcado.
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 26-04-22 P16 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'João Vitor Esteves Soares',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D038-1',NULL);
END;

-- D036: https://drive.google.com/file/d/1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE') > 1
    THROW 51000, 'Origem ETL duplicada: D036.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-02-25 P15 - SOR - ',1,1,NULL,CONVERT(datetime,N'2025-02-05T04:00:00',126),N'Finalizado',N'22/2025',N'P15',N'ETL:SOR:DRIVE:1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE',N'Rua 10, Chácara 179, lote 47/48, apartamento 107, Vicente Pires, Brasília/DF
(CONFIRMAR NO LOCAL)',N'Rua 10, Chácara 179, lote 47/48, apartamento 107, Vicente Pires, Brasília/DF
(CONFIRMAR NO LOCAL)',N'https://maps.app.goo.gl/QBGBYQAdYRvo4iS38',-15.7987778,-48.0162500,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1xkJ3Cwci0HiOsmWMrVGL-nVWNjbqODtE/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-02-25 P15 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01861843100') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D036).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'01861843100';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Maicon William de Oliveira Araújo',NULL,N'01861843100',N'2.630.971 DF',CONVERT(datetime,N'1985-10-25',126),N'Gracilene de Oliveira De Araújo',N'Gelson Galdino de Araújo',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Maicon William de Oliveira Araújo',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'2.630.971 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1985-10-25',126),DataNascimento),NomeMae=COALESCE(N'Gracilene de Oliveira De Araújo',NomeMae),NomePai=COALESCE(N'Gelson Galdino de Araújo',NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D036-1',NULL);
END;

-- D032: https://drive.google.com/file/d/1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ') > 1
    THROW 51000, 'Origem ETL duplicada: D032.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 13-05-25 P14 - SOR - ',1,1,NULL,CONVERT(datetime,N'2025-05-13T04:00:00',126),N'Finalizado',N'000/2025',N'P14',N'ETL:SOR:DRIVE:1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ',N'Quadra 32, Chácara 02 – Pedregal, Novo Gama/GO',N'Quadra 32, Chácara 02 – Pedregal, Novo Gama/GO',N'https://maps.app.goo.gl/nA54QZcjNishWEmo7',-16.1031111,-48.0241389,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1ZkXm8u50BLIB9wxUeODy4khoQyX_pUJZ/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 13-05-25 P14 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'VANDERCI PEREIRA DE SOUZA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D032-1',NULL);
END;

-- D034: https://drive.google.com/file/d/15qhrLhBQpXev4uew-59Oyhi00j1qz8o8/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:15qhrLhBQpXev4uew-59Oyhi00j1qz8o8') > 1
    THROW 51000, 'Origem ETL duplicada: D034.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:15qhrLhBQpXev4uew-59Oyhi00j1qz8o8';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 02-06-23 P14 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-06-02T04:30:00',126),N'Finalizado',N'140/2023',N'P14',N'ETL:SOR:DRIVE:15qhrLhBQpXev4uew-59Oyhi00j1qz8o8',N'Rua 67 Qd. 154 Lote 3, Parque Estrela Dalva, Santo Antonio do Descoberto, Goiás.',N'Rua 67 Qd. 154 Lote 3, Parque Estrela Dalva, Santo Antonio do Descoberto, Goiás.',N'https://goo.gl/maps/evQq1oHwP5kFSjDB8?coh=178572&entry=tt',-15.9308889,-48.2972778,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/15qhrLhBQpXev4uew-59Oyhi00j1qz8o8/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 02-06-23 P14 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JEOVA LOPES DA CRUZ',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D034-1',NULL);
END;

-- D030: https://drive.google.com/file/d/1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo') > 1
    THROW 51000, 'Origem ETL duplicada: D030.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 14-10-26 P12 - SOR - ',1,0,NULL,CONVERT(datetime,N'2026-10-14T04:30:00',126),N'Finalizado',N'178/2026',N'P12',N'ETL:SOR:DRIVE:1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo',N'QSC 19, Chácara 27, Conjunto N, Lote 24 – Taguatinga/DF',N'QSC 19, Chácara 27, Conjunto N, Lote 24 – Taguatinga/DF',N'https://maps.app.goo.gl/RggsKxnEywLwT78K7',-15.8438889,-48.0654722,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1a7SdJjHUFqWIkRUM6UjWs_NR0pD2JyKo/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 14-10-26 P12 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'10162835124') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D030).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'10162835124';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'FELIPE GUSTAVO CARDOSO DA CONCEIÇÃO',NULL,N'10162835124',NULL,CONVERT(datetime,N'2008-06-03',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'FELIPE GUSTAVO CARDOSO DA CONCEIÇÃO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2008-06-03',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D030-1',N'Filiação conforme documento: Luzenir Cardoso de Carvalho');
    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71414089163') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D030).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'71414089163';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ALEXANDRE CARDOSO DA CONCEIÇÃO',NULL,N'71414089163',NULL,CONVERT(datetime,N'2001-11-03',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ALEXANDRE CARDOSO DA CONCEIÇÃO',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-11-03',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D030-2',N'Filiação conforme documento: Luzenir Cardoso de Carvalho');
END;

-- D028: https://drive.google.com/file/d/1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa') > 1
    THROW 51000, 'Origem ETL duplicada: D028.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 04-12-25 P12 - SOR - ',1,0,NULL,CONVERT(datetime,N'2025-12-04T05:00:00',126),N'Finalizado',N'000/2025',N'P12',N'ETL:SOR:DRIVE:1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa',N'Quadra 17, lote 16A - Vila Montes Claros II - Santo Antônio do Descoberto/GO.',N'Quadra 17, lote 16A - Vila Montes Claros II - Santo Antônio do Descoberto/GO.',N'https://maps.app.goo.gl/i17kAqtp7dytg51b9',-15.9578953,-48.2584560,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1FYve7byYbA1F9lBQrvQAx6b3Z6L0p-Oa/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 04-12-25 P12 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07366968145') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D028).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07366968145';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'LUCAS FELIPE PEREIRA',NULL,N'07366968145',N'3741741 SSP/DF',CONVERT(datetime,N'1997-11-05',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'LUCAS FELIPE PEREIRA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3741741 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1997-11-05',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D028-1',N'Filiação conforme documento: Lucilene Laiane Amarante Silva e Cleilton Alberto Pereira');
END;

-- D026: https://drive.google.com/file/d/1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM') > 1
    THROW 51000, 'Origem ETL duplicada: D026.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 12-07-22 P11 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-07-12T04:00:00',126),N'Finalizado',N'000/2022',N'P11',N'ETL:SOR:DRIVE:1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM',N'QN 1, CONJ 23, CASA 16',N'QN 1, CONJ 23, CASA 16',N'https://goo.gl/maps/PCg81Cu5GHk6tzET8',-15.8795556,-48.0026389,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1vglOZII7IrBD4W7W02AuFBE3ABEzc6IM/view
MBA não informado no documento; indicador não marcado.
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 12-07-22 P11 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'WANDERSON FERNANDO DA COSTA',NULL,NULL,NULL,CONVERT(datetime,N'1995-05-31',126),N'Marlene Maria da Costa',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D026-1',NULL);
END;

-- D094: https://drive.google.com/file/d/1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z') > 1
    THROW 51000, 'Origem ETL duplicada: D094.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-11-23 P9 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-11-08T05:00:00',126),N'Finalizado',N'207/2023',N'P9',N'ETL:SOR:DRIVE:1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z',N'QNN 20, conjunto F, casa 21 – Guariroba/DF',N'QNN 20, conjunto F, casa 21 – Guariroba/DF',N'https://maps.app.goo.gl/C7jSp15Jy4RhTr4s8',-15.8293611,-48.1121667,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1-f5pcCf58jCEn9uBW9sepdEzoqyDJH5Z/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-11-23 P9 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'',NULL,NULL,N'2750188 SSPDF',CONVERT(datetime,N'1993-11-28',126),N'Monica Valeria Araujo Oliviera Scapim',N'Mauro Cesar Scapim',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D094-1',NULL);
END;

-- D092: https://drive.google.com/file/d/1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P') > 1
    THROW 51000, 'Origem ETL duplicada: D092.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 05-10-23 P9 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-10-05T05:00:00',126),N'Finalizado',N'258/2023',N'P9',N'ETL:SOR:DRIVE:1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P',N'Quadra 5, conjunto H, casa 21 – VARJÃO/DF',N'Quadra 5, conjunto H, casa 21 – VARJÃO/DF',N'https://maps.app.goo.gl/Zcyg7MGsLFEfjekE7',-15.7086148,-47.8753215,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1XIhos0RwTv8PKSrIRIu6HR4j69p4Mv8P/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 05-10-23 P9 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08738075105') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D092).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'08738075105';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'Ana Carolina de Jesus Silva',NULL,N'08738075105',N'3.606.659 DF',CONVERT(datetime,N'2000-02-19',126),N'Pedrolina de Jesus Soares',N'José Augustinho da Silva',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'Ana Carolina de Jesus Silva',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'3.606.659 DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'2000-02-19',126),DataNascimento),NomeMae=COALESCE(N'Pedrolina de Jesus Soares',NomeMae),NomePai=COALESCE(N'José Augustinho da Silva',NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D092-1',NULL);
END;

-- D090: https://drive.google.com/file/d/1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk') > 1
    THROW 51000, 'Origem ETL duplicada: D090.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 31-07-23 P8 - SOR - ',1,0,NULL,CONVERT(datetime,N'2023-07-31T05:30:00',126),N'Finalizado',N'195/2023',N'P8',N'ETL:SOR:DRIVE:1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk',N'Rua 04, Chácara 28 B, Casa 39 B, Condomínio Shalom, Vicente Pires/DF.',N'Rua 04, Chácara 28 B, Casa 39 B, Condomínio Shalom, Vicente Pires/DF.',N'https://goo.gl/maps/2RQtuS4aX3CY5NjV9',-15.8125833,-48.0395556,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1oeOddGl4AuOncU1GH6Y1GgPVVGfA6Vkk/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 31-07-23 P8 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70304246115') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D090).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'70304246115';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELIELSON ALVES DA SILVA',NULL,N'70304246115',N'1669006 SSP/DF',CONVERT(datetime,N'1980-03-17',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELIELSON ALVES DA SILVA',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(N'1669006 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1980-03-17',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D090-1',N'Filiação conforme documento: Maria Do Socorro Silva e Manoel Luiz da Silva');
END;

-- D048: https://drive.google.com/file/d/1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb') > 1
    THROW 51000, 'Origem ETL duplicada: D048.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 15-10-25 P2 - SOR - ',0,1,NULL,CONVERT(datetime,N'2025-10-15T03:40:00',126),N'Finalizado',N'182/2025',N'P2',N'ETL:SOR:DRIVE:1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb',N'CONDOMÍNIO PORTO RICO, QUADRA 27, LOTE 13 – SANTA MARIA/DF.',N'CONDOMÍNIO PORTO RICO, QUADRA 27, LOTE 13 – SANTA MARIA/DF.',N'https://maps.app.goo.gl/XifU5d7ksiHCfxrQ8',-16.0425000,-48.0158056,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1UfeKL0OwCp0BT99XNQQHCzfVKc8nmYMb/view
MBA não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 15-10-25 P2 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07659524160') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D048).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'07659524160';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RHAMYNNE SCHINYDER ARAUJO BANGUIS',NULL,N'07659524160',NULL,CONVERT(datetime,N'2001-09-01',126),N'ELIZABETE PEREIRA DE ARAUJO',NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RHAMYNNE SCHINYDER ARAUJO BANGUIS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'2001-09-01',126),DataNascimento),NomeMae=COALESCE(N'ELIZABETE PEREIRA DE ARAUJO',NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D048-1',NULL);
END;

-- D050: https://drive.google.com/file/d/1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ') > 1
    THROW 51000, 'Origem ETL duplicada: D050.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 20-04-22 P2 - SOR - ',0,0,NULL,CONVERT(datetime,N'2022-04-20T04:10:00',126),N'Finalizado',N'000/2022',N'P2',N'ETL:SOR:DRIVE:1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ',N'QUADRA 3 – CONJUNTO 04 – CASA 15 – DNOCS',N'QUADRA 3 – CONJUNTO 04 – CASA 15 – DNOCS',N'https://goo.gl/maps/mX1cxEACtkWLmSno9',-15.6645278,-47.7982500,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1RDdKV0XIGQb5akCFRx3t-VQ2xoCLLJaQ/view
MBA não informado no documento; indicador não marcado.
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 20-04-22 P2 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'JONATHAN LOPES FONTENELE',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D050-1',NULL);
END;

-- D053: https://drive.google.com/file/d/1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S') > 1
    THROW 51000, 'Origem ETL duplicada: D053.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 13-10-26 P20 - SOR - ',1,0,NULL,CONVERT(datetime,N'2026-10-13T11:00:00',126),N'Finalizado',N'175/2026',N'P20',N'ETL:SOR:DRIVE:1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S',N'Fundos das Chácaras',N'Fundos das Chácaras',N'https://maps.app.goo.gl/2ryMfXbc9TJmLZDs9',-16.0017471,-48.0658485,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1AxCUnt1NZVFluQGImd-yF91_4WpEyQ-S/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 13-10-26 P20 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03983997198') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D053).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'03983997198';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'PHILIPE MOREIRA DE FREITAS',N'FALCÃO',N'03983997198',N'2.918.217 SSP/DF',CONVERT(datetime,N'1992-08-08',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'PHILIPE MOREIRA DE FREITAS',Nome),Alcunha=COALESCE(N'FALCÃO',Alcunha),RG=COALESCE(N'2.918.217 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1992-08-08',126),DataNascimento),NomeMae=COALESCE(NULL,NomeMae),NomePai=COALESCE(NULL,NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D053-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'KAUE RODRIGUES BORGES',N'BEIÇO',NULL,N'4.345.800 SSP/DF',CONVERT(datetime,N'2007-11-20',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D053-2',NULL);
END;

-- D051: https://drive.google.com/file/d/1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7') > 1
    THROW 51000, 'Origem ETL duplicada: D051.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 30-09-26 P20 - SOR - ',1,0,NULL,CONVERT(datetime,N'2026-09-30T05:00:00',126),N'Finalizado',N'166/2026',N'P20',N'ETL:SOR:DRIVE:1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7',N'Rua das Figueiras Gleba B CH. 16 Lt. 13, RESIDENCIAL IPÊ, Ponte Alta, Gama/DF.',N'Rua das Figueiras Gleba B CH. 16 Lt. 13, RESIDENCIAL IPÊ, Ponte Alta, Gama/DF.',N'https://maps.app.goo.gl/aSzLxE5HcZQ7K9Sc9',-15.9606182,-48.0316375,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1RuGEAu430E3KG8GPaspLzJOMwDLZ9OL7/view
MP não informado no documento; indicador não marcado.',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 30-09-26 P20 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'MATHEUS CARVALHO SANDES',NULL,NULL,N'3500732 SSP/DF',CONVERT(datetime,N'1997-02-09',126),NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D051-1',NULL);
END;

-- D054: https://drive.google.com/file/d/17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU') > 1
    THROW 51000, 'Origem ETL duplicada: D054.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 04-09-26 P24 - SOR - ',1,1,N'0719329-74.2026.8.07.0001',CONVERT(datetime,N'2026-09-04T04:15:00',126),N'Finalizado',N'154/2026',N'P24',N'ETL:SOR:DRIVE:17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU',N'QNR 5, Conjunto K, Lote 8, Ceilândia/DF',N'QNR 5, Conjunto K, Lote 8, Ceilândia/DF',N'https://maps.app.goo.gl/EwXi6ycYdfJicNnD6',-15.7964167,-48.1621111,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/17eY4WoTNj6Hw8jhjPenpCGDOFhy105iU/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 04-09-26 P24 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06262002103') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D054).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'06262002103';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'ELIAS JOSÉ GONCALVES',N'DENTÃO',N'06262002103',N'3344864 SSP/DF',CONVERT(datetime,N'1993-11-03',126),N'NAIR LUIZ GONÇALVES',N'AECIO JOSE GONÇALVES',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'ELIAS JOSÉ GONCALVES',Nome),Alcunha=COALESCE(N'DENTÃO',Alcunha),RG=COALESCE(N'3344864 SSP/DF',RG),DataNascimento=COALESCE(CONVERT(datetime,N'1993-11-03',126),DataNascimento),NomeMae=COALESCE(N'NAIR LUIZ GONÇALVES',NomeMae),NomePai=COALESCE(N'AECIO JOSE GONÇALVES',NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D054-1',NULL);
END;

-- D060: https://drive.google.com/file/d/1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM') > 1
    THROW 51000, 'Origem ETL duplicada: D060.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 31-03-23 P24 - SOR - ',1,1,NULL,CONVERT(datetime,N'2023-03-31T04:15:00',126),N'Finalizado',N'000/2023',N'P24',N'ETL:SOR:DRIVE:1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM',N'QNO 9, CONJUNTO C, LOTE 35, CEILÂNDIA',N'QNO 9, CONJUNTO C, LOTE 35, CEILÂNDIA',N'https://goo.gl/maps/JnNSiYpfW6vfJRf17',-15.8006111,-48.1269167,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1QkhbqWFknHBEpFbGeg0BCR6KbdWgEdLM/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 31-03-23 P24 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RAFAEL MONTEIRO QUARESMA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D060-1',NULL);
    SET @A=NULL;
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RAYANE RODRIGUES SILVA',NULL,NULL,NULL,NULL,NULL,NULL,@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D060-2',NULL);
END;

-- D057: https://drive.google.com/file/d/1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF/view
SET @P=NULL;
IF (SELECT COUNT(*) FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF') > 1
    THROW 51000, 'Origem ETL duplicada: D057.', 1;
SELECT @P=ID FROM dbo.Planejamento WITH (UPDLOCK,HOLDLOCK) WHERE Objetivo=N'ETL:SOR:DRIVE:1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF';
IF @P IS NULL
BEGIN
    INSERT dbo.Planejamento (SecaoID,CriadorOperadorID,Titulo,MBA,MP,NumeroMBA,DataPrevista,Situacao,OrdemServico,UnidadeApoio,Objetivo,Endereco,Referencia,Link_Endereco_Alvo,Latitude,Longitude,Particularidades,DataHoraCriacao,DataHoraAtualizacao,AtualizadoPorOperadorID)
    VALUES (@Secao,@Criador,N'Planejamento 08-04-22 P24 - SOR - ',1,1,NULL,CONVERT(datetime,N'2022-04-08T03:00:00',126),N'Finalizado',N'000/2022',N'P24',N'ETL:SOR:DRIVE:1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF',N'QR 1033, Conjunto 01, Casa 23, Samambaia/DF',N'QR 1033, Conjunto 01, Casa 23, Samambaia/DF',N'https://goo.gl/maps/m56rtJwe4Ut3NdcM7',-15.8872778,-48.1490000,N'Importação histórica conferida. Origem: https://drive.google.com/file/d/1_Fej7_aDmm0ugz7_fzJva5AU3_pzH7hF/view',@Agora,@Agora,@Criador);
    SET @P=CONVERT(int,SCOPE_IDENTITY());
    UPDATE dbo.Planejamento SET Titulo=N'Planejamento 08-04-22 P24 - SOR - '+CONVERT(varchar(12),@P) WHERE ID=@P;

    SET @A=NULL;
    IF (SELECT COUNT(*) FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05459584159') > 1 THROW 51000, 'CPF duplicado na base; revisar antes da carga (D057).', 1;
    SELECT @A=ID FROM dbo.Alvo WITH (UPDLOCK,HOLDLOCK) WHERE CPF=N'05459584159';
    IF @A IS NULL
    BEGIN
        INSERT dbo.Alvo (Nome,Alcunha,CPF,RG,DataNascimento,NomeMae,NomePai,DataHoraCriacao) VALUES (N'RUBEM LINO RAMOS',NULL,N'05459584159',NULL,CONVERT(datetime,N'1996-02-28',126),N'Creunice Lino da Silva',N'Augusto Saldanha Ramos Neto',@Agora);
        SET @A=CONVERT(int,SCOPE_IDENTITY());
    END
    ELSE UPDATE dbo.Alvo SET Nome=COALESCE(N'RUBEM LINO RAMOS',Nome),Alcunha=COALESCE(NULL,Alcunha),RG=COALESCE(NULL,RG),DataNascimento=COALESCE(CONVERT(datetime,N'1996-02-28',126),DataNascimento),NomeMae=COALESCE(N'Creunice Lino da Silva',NomeMae),NomePai=COALESCE(N'Augusto Saldanha Ramos Neto',NomePai) WHERE ID=@A;
    INSERT dbo.PlanejamentoAlvo (PlanejamentoID,AlvoID,Codigo,Observacoes) VALUES (@P,@A,N'D057-1',NULL);
END;");
        }
        public override void Down()
        {
            // Pessoas reutilizadas por CPF podem ter vínculos posteriores; não excluir automaticamente.
            throw new NotSupportedException("Carga histórica: reversão exige revisão dos vínculos e restauração dos dados anteriores.");
        }
    }
}
