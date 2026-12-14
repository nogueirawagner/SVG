namespace SVG.Infra.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class _202612141200 : DbMigration
    {
        public override void Up()
        {
            // Endereco tem até 1000 caracteres Unicode. Limitar a chave sem truncar o endereço original.
            Sql(@"IF COL_LENGTH('dbo.Planejamento','EnderecoPesquisa') IS NULL
                ALTER TABLE dbo.Planejamento ADD EnderecoPesquisa AS
                (CONVERT(nvarchar(450),LTRIM(Endereco)) COLLATE Latin1_General_100_CI_AI) PERSISTED;");
            Sql(@"IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Planejamento') AND name='IX_Planejamento_Endereco')
                CREATE INDEX IX_Planejamento_Endereco ON dbo.Planejamento(EnderecoPesquisa) INCLUDE (Endereco, Latitude, Longitude);");
        }
        public override void Down()
        {
            Sql(@"IF EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Planejamento') AND name='IX_Planejamento_Endereco')
                DROP INDEX IX_Planejamento_Endereco ON dbo.Planejamento;");
            Sql(@"IF COL_LENGTH('dbo.Planejamento','EnderecoPesquisa') IS NOT NULL
                ALTER TABLE dbo.Planejamento DROP COLUMN EnderecoPesquisa;");
        }
    }
}
