using System.Diagnostics;
using System.Text.Json;
using SVG.Domain.Interfaces.Services;

namespace SVG.Infra.Storage;

// PDFs ficam separados dos anexos, fora de wwwroot.
public sealed class ArmazenamentoPlanejamentoPdfLocal(string raiz, string? raizAnexosAnterior = null) : IArmazenamentoPlanejamentoPdf
{
    private readonly string raiz = Path.GetFullPath(raiz);
    private readonly string? raizAnterior = raizAnexosAnterior == null ? null : Path.GetFullPath(raizAnexosAnterior);

    public byte[] ObterOuGerar(int planejamentoId, string secao, string nomeArquivo, Func<byte[]> gerar)
    {
        ArgumentNullException.ThrowIfNull(gerar);
        var indice = Indice(planejamentoId);
        Directory.CreateDirectory(Path.GetDirectoryName(indice)!);
        using var trava = Bloquear();
        string destino;
        if (File.Exists(indice)) destino = LerDestino(indice);
        else
        {
            var pasta = Path.Combine(raiz, NomeSeguro(secao));
            Directory.CreateDirectory(pasta);
            var nome = NomeSeguro(Path.GetFileNameWithoutExtension(NomeSeguro(nomeArquivo)));
            destino = Path.Combine(pasta, nome + ".pdf");
            // Não sobrescreve PDFs de outro planejamento nem documentos colocados manualmente.
            var ocupados = Directory.EnumerateFiles(Path.GetDirectoryName(indice)!, "*.json")
                .Select(LerDestino).ToHashSet(StringComparer.OrdinalIgnoreCase);
            int tentativa = 0;
            while (File.Exists(destino) || ocupados.Contains(destino))
            {
                var sufixo = tentativa++ == 0 ? $" [{planejamentoId}]" : $" [{planejamentoId}-{tentativa}]";
                destino = Path.Combine(pasta, nome + sufixo + ".pdf");
            }
            // O vínculo por ID permite reutilizar/excluir mesmo após mudança do título ou da seção.
            GravarCompleto(indice, JsonSerializer.SerializeToUtf8Bytes(Path.GetRelativePath(raiz, destino)));
        }
        if (File.Exists(destino)) return File.ReadAllBytes(destino);
        Directory.CreateDirectory(Path.GetDirectoryName(destino)!);
        var anterior = CaminhoAnterior(planejamentoId);
        var conteudo = anterior != null && File.Exists(anterior) ? File.ReadAllBytes(anterior) : gerar();
        if (conteudo.Length < 5 || !conteudo.AsSpan(0, 5).SequenceEqual("%PDF-"u8))
            throw new InvalidDataException("O gerador não retornou um PDF válido.");
        GravarCompleto(destino, conteudo);
        // Só remove o legado após publicar o arquivo completo no novo diretório.
        if (anterior != null && File.Exists(anterior)) File.Delete(anterior);
        return conteudo;
    }

    public void Excluir(int planejamentoId)
    {
        var indice = Indice(planejamentoId);
        if (Directory.Exists(Path.GetDirectoryName(indice)))
        {
            using var trava = Bloquear();
            if (File.Exists(indice))
            {
                File.Delete(LerDestino(indice));
                File.Delete(indice);
            }
        }
        var anterior = CaminhoAnterior(planejamentoId);
        if (anterior != null && File.Exists(anterior)) File.Delete(anterior);
    }

    private string Indice(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));
        return Path.Combine(raiz, ".indice-pdf", id.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".json");
    }

    private string? CaminhoAnterior(int id) => raizAnterior == null ? null :
        Path.Combine(raizAnterior, "Imagens", "Planejamento", id.ToString(System.Globalization.CultureInfo.InvariantCulture), "planejamento.pdf");

    private string LerDestino(string indice)
    {
        var relativo = JsonSerializer.Deserialize<string>(File.ReadAllBytes(indice))
            ?? throw new InvalidDataException("Índice de PDF inválido.");
        var partes = relativo.Replace('\\', '/').Split('/');
        if (partes.Length != 2 || partes.Any(p => p != NomeSeguro(p)) ||
            !partes[1].EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Caminho de PDF inválido.");
        return Path.Combine(raiz, partes[0], partes[1]);
    }

    private static string NomeSeguro(string valor)
    {
        var nome = new string(valor.Select(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c) ? '-' : c).ToArray()).Trim().TrimEnd('.');
        if (string.IsNullOrWhiteSpace(nome)) throw new ArgumentException("Informe a seção e o nome do PDF.");
        var baseNome = nome.Split('.')[0].ToUpperInvariant();
        if (baseNome is "CON" or "PRN" or "AUX" or "NUL" ||
            (baseNome.Length == 4 && (baseNome.StartsWith("COM") || baseNome.StartsWith("LPT")) && char.IsDigit(baseNome[3])))
            nome = "_" + nome;
        return nome;
    }

    private static void GravarCompleto(string destino, byte[] conteudo)
    {
        var temporario = Path.Combine(Path.GetDirectoryName(destino)!, $"{Guid.NewGuid():N}.tmp");
        try
        {
            using (var arquivo = new FileStream(temporario, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { arquivo.Write(conteudo); arquivo.Flush(true); }
            File.Move(temporario, destino);
        }
        finally { if (File.Exists(temporario)) File.Delete(temporario); }
    }

    private FileStream Bloquear()
    {
        var tempo = Stopwatch.StartNew();
        while (true)
        {
            try
            {
                // Serializa também a reserva de nomes entre planejamentos com o mesmo título.
                return new FileStream(Path.Combine(raiz, ".indice-pdf", ".lock"), FileMode.OpenOrCreate,
                    FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose);
            }
            catch (IOException ex) when ((ex.HResult & 0xffff) is 32 or 33 && tempo.Elapsed < TimeSpan.FromSeconds(60))
            { Thread.Sleep(50); }
        }
    }
}
