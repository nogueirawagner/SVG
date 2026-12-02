using System.Reflection;
using System.Data.Entity.Migrations.Infrastructure;
using System.Data.Entity.Migrations.Model;
using System.IO.Compression;
using System.Xml.Linq;
using SVG.Domain.Configurations.Interface;
using SVG.Domain.Entities.Identity;
using SVG.Domain.Interfaces.Repositories;
using SVG.Domain.Interfaces.Services;
using SVG.Infra.Migrations;

public static class UsuarioDatasChecks
{
    public static async Task Run()
    {
        var checks = 0;
        void Check(bool condition, string message) { if (!condition) throw new Exception(message); checks++; }
        T Proxy<T>(Func<string, object?[]?, object?> handler) where T : class
        {
            var proxy = DispatchProxy.Create<T, RepositoryProxy>();
            ((RepositoryProxy)(object)proxy).Handler = handler;
            return proxy;
        }
        Usuario? stored = null;
        int adds = 0, updates = 0;
        var repository = Proxy<IUsuarioRepository>((method, args) => {
            if (method is "ObterPorLoginAsync" or "ObterPorIdAsync") return Task.FromResult(stored);
            if (method == "Add") { stored = (Usuario)args![0]!; adds++; return null; }
            if (method == "Update") { stored = (Usuario)args![0]!; updates++; return null; }
            throw new Exception(method);
        });
        var passwords = Proxy<IPasswordService>((method, args) => method == "Hash" ? "hash:" + args![1]
            : ((Usuario)args![0]!).PasswordHash == "hash:" + args[1]);
        var roles = Proxy<IRoleRepository>((m, a) => new SVG.Domain.TiposEstruturados.Auth.XRole { ID = 1, Nome = "Operador" });
        var service = new UsuarioService(repository, passwords, roles);
        var before = DateTime.UtcNow;
        var user = new Usuario { ID = 1, Login = "1001", Ativo = true, DataHoraCriacao = new DateTime(2000, 1, 1), DataHoraAlteracao = before };
        await service.CriarUsuarioComSenhaAsync(user, "Inicial!1");
        Check(adds == 1 && user.DataHoraCriacao >= before && user.DataHoraCriacao <= DateTime.UtcNow && user.DataHoraCriacao.Kind == DateTimeKind.Utc, "Criação não gravou data UTC atual.");
        Check(user.DataHoraAlteracao == user.DataHoraCriacao, "Datas iniciais devem ser iguais.");
        var creation = user.DataHoraCriacao;
        before = DateTime.UtcNow;
        await service.AlterarSenhaAsync(1, "Inicial!1", "Nova!1");
        Check(updates == 1 && user.DataHoraAlteracao >= before && user.DataHoraAlteracao <= DateTime.UtcNow && user.DataHoraCriacao == creation, "Troca de senha alterou criação ou não registrou alteração.");
        var previousChange = user.DataHoraAlteracao;
        try { await service.AlterarSenhaAsync(1, "Errada!1", "Nova!2"); throw new InvalidOperationException("Senha errada aceita."); }
        catch (Exception ex) when (ex.Message == "Senha atual inválida") { }
        Check(updates == 1 && user.DataHoraAlteracao == previousChange && user.DataHoraCriacao == creation, "Falha modificou auditoria.");
        before = DateTime.UtcNow;
        await service.RedefinirSenhaAsync(1, "Nova!2");
        Check(updates == 2 && user.DataHoraAlteracao >= before && user.DataHoraAlteracao >= previousChange && user.DataHoraCriacao == creation, "Recuperação não atualizou auditoria corretamente.");
        await service.CriarSenhaAsync(1, "Nova!3");
        Check(updates == 3 && user.DataHoraCriacao == creation && user.DataHoraAlteracao >= before, "Definição de senha não persistiu auditoria.");
        user.Ativo = false;
        previousChange = user.DataHoraAlteracao;
        try { await service.RedefinirSenhaAsync(1, "Nova!4"); throw new Exception("Inativo aceito."); }
        catch (InvalidOperationException) { }
        Check(updates == 3 && user.DataHoraAlteracao == previousChange, "Recuperação rejeitada mudou auditoria.");
        stored = null;
        var another = new Usuario { ID = 2, Login = "1002" };
        before = DateTime.UtcNow;
        await service.CriarUsuarioAsync(another);
        Check(adds == 2 && another.DataHoraCriacao >= before && another.DataHoraAlteracao == another.DataHoraCriacao, "Criação sem senha não auditada.");
        var original = another.DataHoraCriacao;
        try { await service.CriarUsuarioAsync(another); throw new InvalidOperationException("Duplicado aceito."); }
        catch (Exception ex) when (ex.Message == "Já existe um usuário com este login.") { }
        Check(adds == 2 && another.DataHoraCriacao == original, "Duplicação sobrescreveu criação.");

        IEnumerable<MigrationOperation> Operations(System.Data.Entity.Migrations.DbMigration migration) =>
            (IEnumerable<MigrationOperation>)typeof(System.Data.Entity.Migrations.DbMigration)
                .GetProperty("Operations", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(migration)!;
        var migration = new _202612021200();
        migration.Up();
        var columns = Operations(migration).OfType<AddColumnOperation>().ToArray();
        Check(columns.Length == 2 && columns.All(c => c.Table == "dbo.Usuario" && c.Column.IsNullable == false && c.Column.StoreType == "datetime2" && c.Column.DefaultValue == null && c.Column.DefaultValueSql == "SYSUTCDATETIME()"), "Migration deve preencher as duas datas e impedir NULL.");
        var rollback = new _202612021200(); rollback.Down();
        Check(Operations(rollback).OfType<DropColumnOperation>().Count() == 2, "Rollback não remove ambas as colunas.");
        var actual = PlanejamentoSchemaChecks.BuildModel();
        using var bytes = new MemoryStream(Convert.FromBase64String(((IMigrationMetadata)migration).Target));
        using var gzip = new GZipStream(bytes, CompressionMode.Decompress);
        var snapshot = XDocument.Load(gzip);
        foreach (var ns in new[] { "http://schemas.microsoft.com/ado/2009/11/edm/ssdl", "http://schemas.microsoft.com/ado/2009/11/edm" })
        {
            XNamespace schema = ns;
            foreach (var name in new[] { "DataHoraCriacao", "DataHoraAlteracao" })
            {
                var a = actual.Descendants(schema + "EntityType").Single(e => (string?)e.Attribute("Name") == "Usuario").Elements(schema + "Property").Single(e => (string?)e.Attribute("Name") == name);
                var b = snapshot.Descendants(schema + "EntityType").Single(e => (string?)e.Attribute("Name") == "Usuario").Elements(schema + "Property").Single(e => (string?)e.Attribute("Name") == name);
                Check((string?)a.Attribute("Type") == (string?)b.Attribute("Type") && ((string?)a.Attribute("Nullable") ?? "true") == ((string?)b.Attribute("Nullable") ?? "true"), "Snapshot e modelo divergem: " + name);
            }
        }
        XNamespace mapping = "http://schemas.microsoft.com/ado/2009/11/mapping/cs";
        var fragment = snapshot.Descendants(mapping + "EntityTypeMapping").Single(e => (string?)e.Attribute("TypeName") == "CodeFirstNamespace.Usuario");
        Check(new[] { "DataHoraCriacao", "DataHoraAlteracao" }.All(n => fragment.Descendants(mapping + "ScalarProperty").Any(p => (string?)p.Attribute("Name") == n && (string?)p.Attribute("ColumnName") == n)), "Snapshot sem mapeamento das datas.");
        Console.WriteLine($"Datas de usuário: {checks} verificações passaram, sem conexão ao banco.");
    }
}

