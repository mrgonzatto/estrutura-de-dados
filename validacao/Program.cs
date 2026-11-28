using System.Diagnostics;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = new UTF8Encoding(false);
string configuracao = args.FirstOrDefault() ?? "Debug";
if (configuracao is not ("Debug" or "Release")) throw new ArgumentException("Use Debug ou Release.");
DirectoryInfo? diretorio = new(AppContext.BaseDirectory);
while (diretorio is not null && !File.Exists(Path.Combine(diretorio.FullName, "catalogo.json"))) diretorio = diretorio.Parent;
string raiz = diretorio?.FullName ?? throw new DirectoryNotFoundException("Catálogo não encontrado.");
using var documento = JsonDocument.Parse(File.ReadAllText(Path.Combine(raiz, "catalogo.json")));
int falhas = 0;
foreach (var caso in documento.RootElement.EnumerateArray())
{
    string projeto = caso.GetProperty("projeto").GetString()!;
    string pasta = Path.GetDirectoryName(Path.Combine(raiz, projeto))!;
    string dll = Path.Combine(pasta, "bin", configuracao, "net10.0", Path.GetFileNameWithoutExtension(projeto) + ".dll");
    string esperado = Normalizar(File.ReadAllText(Path.Combine(raiz, caso.GetProperty("saida").GetString()!)));
    try
    {
        var normal = await Executar(dll, false);
        if (normal.Codigo != 0 || Normalizar(normal.Saida) != esperado)
            throw new Exception($"Demonstração divergente. Código={normal.Codigo}\nEsperado:\n{esperado}\nObtido:\n{normal.Saida}\n{normal.Erro}");
        var testes = await Executar(dll, true);
        if (testes.Codigo != 0 || !testes.Saida.Contains("VERIFICAÇÃO OK", StringComparison.Ordinal))
            throw new Exception($"Verificação interna falhou. Código={testes.Codigo}\n{testes.Saida}\n{testes.Erro}");
        Console.WriteLine($"OK {caso.GetProperty("numero").GetInt32():00} — {caso.GetProperty("titulo").GetString()}");
    }
    catch (Exception e) { falhas++; Console.Error.WriteLine($"FALHA {projeto}: {e.Message}"); }
}
Console.WriteLine($"Resultado: {documento.RootElement.GetArrayLength() - falhas}/{documento.RootElement.GetArrayLength()} exemplos aprovados.");
return falhas == 0 ? 0 : 1;

static string Normalizar(string valor) => valor.Replace("\r\n", "\n").Replace('\r', '\n').TrimEnd();
static async Task<(int Codigo, string Saida, string Erro)> Executar(string dll, bool verificar)
{
    if (!File.Exists(dll)) throw new FileNotFoundException("Execute dotnet build antes da validação.", dll);
    var inicio = new ProcessStartInfo("dotnet")
    {
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        StandardOutputEncoding = Encoding.UTF8,
        StandardErrorEncoding = Encoding.UTF8
    };
    inicio.ArgumentList.Add(dll);
    if (verificar) inicio.ArgumentList.Add("--verificar");
    using var processo = Process.Start(inicio) ?? throw new InvalidOperationException("Não iniciou.");
    var saida = processo.StandardOutput.ReadToEndAsync();
    var erro = processo.StandardError.ReadToEndAsync();
    using var limite = new CancellationTokenSource(TimeSpan.FromSeconds(30));
    try { await processo.WaitForExitAsync(limite.Token); }
    catch (OperationCanceledException) { processo.Kill(entireProcessTree: true); throw new TimeoutException("Exemplo excedeu 30 segundos."); }
    return (processo.ExitCode, await saida, await erro);
}
