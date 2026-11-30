using SVG.Infra.Storage;

public static class PlanejamentoPdfCacheChecks
{
    public static void Run()
    {
        var temporario = Path.GetFullPath(Path.GetTempPath());
        var raiz = Path.Combine(temporario, "svg-pdf-cache-" + Guid.NewGuid().ToString("N"));
        var documentos = Path.Combine(raiz, "Documentacao", "Planejamento Operacoes");
        var legado = Path.Combine(raiz, "anexos");
        var cache = new ArmazenamentoPlanejamentoPdfLocal(documentos, legado);
        const string nome = "Planejamento 25-11-26 P30 - SOR - 1.pdf";
        var destino = Path.Combine(documentos, "SOR", nome);
        int geracoes = 0;
        var esperado = System.Text.Encoding.ASCII.GetBytes("%PDF-1.7\nconteudo de teste\n%%EOF");
        var outro = System.Text.Encoding.ASCII.GetBytes("%PDF-1.7\noutro planejamento\n%%EOF");
        void Check(bool ok, string msg) { if (!ok) throw new Exception(msg); }
        try
        {
            Parallel.For(0, 8, _ =>
            {
                var resultado = new ArmazenamentoPlanejamentoPdfLocal(documentos, legado).ObterOuGerar(1, "SOR", nome, () =>
                { Interlocked.Increment(ref geracoes); Thread.Sleep(30); return esperado; });
                Check(resultado.SequenceEqual(esperado), "Cache retornou PDF incompleto.");
            });
            Check(geracoes == 1 && File.ReadAllBytes(destino).SequenceEqual(esperado), "PDF não foi salvo por seção/título ou foi gerado novamente.");
            Check(cache.ObterOuGerar(1, "Seção renomeada", "Outro título.pdf", () => throw new Exception("Gerou novamente")).SequenceEqual(esperado), "Perdeu vínculo por ID.");
            cache.ObterOuGerar(2, "SOR", nome, () => outro);
            Check(File.ReadAllBytes(Path.Combine(documentos, "SOR", "Planejamento 25-11-26 P30 - SOR - 1 [2].pdf")).SequenceEqual(outro), "Colisão de títulos não isolada.");
            cache.ObterOuGerar(3, "SOE II", nome, () => outro);
            Check(File.Exists(Path.Combine(documentos, "SOE II", nome)), "Seções não foram separadas.");
            cache.Excluir(1);
            Check(!File.Exists(destino) && cache.ObterOuGerar(2, "SOR", nome, () => throw new Exception()).SequenceEqual(outro), "Exclusão afetou outro planejamento.");
            try { cache.ObterOuGerar(1, "SOR", nome, () => throw new InvalidOperationException("Falha simulada")); }
            catch (InvalidOperationException) { }
            Check(!File.Exists(destino) && !Directory.EnumerateFiles(documentos, "*.tmp", SearchOption.AllDirectories).Any(), "Falha deixou arquivo incompleto.");
            try { cache.ObterOuGerar(1, "SOR", nome, () => Array.Empty<byte>()); throw new Exception("Conteúdo inválido aceito"); }
            catch (InvalidDataException) { }
            Check(cache.ObterOuGerar(1, "SOR", nome, () => esperado).SequenceEqual(esperado), "Falha impediu nova tentativa.");
            try { cache.ObterOuGerar(-1, "SOR", nome, () => esperado); throw new Exception("ID inválido aceito"); }
            catch (ArgumentOutOfRangeException) { }

            var anterior = Path.Combine(legado, "Imagens", "Planejamento", "4", "planejamento.pdf");
            Directory.CreateDirectory(Path.GetDirectoryName(anterior)!);
            File.WriteAllBytes(anterior, esperado);
            Check(cache.ObterOuGerar(4, "SOR", "Legado.pdf", () => throw new Exception("Regenerou legado")).SequenceEqual(esperado), "Não reutilizou legado.");
            Check(!File.Exists(anterior) && File.Exists(Path.Combine(documentos, "SOR", "Legado.pdf")), "Não transferiu PDF antigo.");
            cache.Excluir(4);
            Check(!File.Exists(Path.Combine(documentos, "SOR", "Legado.pdf")), "Exclusão deixou PDF no diretório novo.");

            cache.ObterOuGerar(5, "../SOR", "../../fora.pdf", () => esperado);
            Check(File.Exists(Path.Combine(documentos, "..-SOR", "..-..-fora.pdf")), "Nome não foi neutralizado.");
            var protegido = Path.Combine(raiz, "preservar.pdf");
            File.WriteAllBytes(protegido, esperado);
            File.WriteAllText(Path.Combine(documentos, ".indice-pdf", "6.json"), "\"../../preservar.pdf\"");
            try { cache.Excluir(6); throw new Exception("Índice com caminho externo aceito"); }
            catch (InvalidDataException) { }
            Check(File.Exists(protegido), "Exclusão escapou da raiz.");
        }
        finally
        {
            // Apaga exclusivamente a árvore temporária criada por esta execução.
            var alvo = Path.GetFullPath(raiz);
            if (!alvo.StartsWith(Path.TrimEndingDirectorySeparator(temporario) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || !Path.GetFileName(alvo).StartsWith("svg-pdf-cache-", StringComparison.Ordinal))
                throw new InvalidOperationException("Diretório de teste inesperado.");
            if (Directory.Exists(alvo)) Directory.Delete(alvo, true);
        }
        Console.WriteLine("PDF persistido: pastas por seção, nomes, colisões, reutilização, legado, concorrência e exclusão verificados.");
    }
}
