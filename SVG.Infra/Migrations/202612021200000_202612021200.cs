namespace SVG.Infra.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class _202612021200 : DbMigration
    {
        public override void Up()
        {
            // Preenche os registros existentes com o horário UTC da migration.
            // O default também cobre inserções feitas fora do serviço.
            AddColumn("dbo.Usuario", "DataHoraCriacao", c => c.DateTime(nullable: false, precision: 7, defaultValueSql: "SYSUTCDATETIME()", storeType: "datetime2"));
            AddColumn("dbo.Usuario", "DataHoraAlteracao", c => c.DateTime(nullable: false, precision: 7, defaultValueSql: "SYSUTCDATETIME()", storeType: "datetime2"));
        }

        public override void Down()
        {
            DropColumn("dbo.Usuario", "DataHoraAlteracao");
            DropColumn("dbo.Usuario", "DataHoraCriacao");
        }
    }
}
