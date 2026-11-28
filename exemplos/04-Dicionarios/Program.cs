var veiculos = new Dictionary<string, string>();
veiculos.Add("ABC1D23", "Hatch azul");
if (veiculos.TryGetValue("ABC1D23", out var modelo)) Console.WriteLine($"ABC1D23: {modelo}");
veiculos["ABC1D23"] = "Hatch azul revisado";
Console.WriteLine($"Atualizado: {veiculos["ABC1D23"]}");
Console.WriteLine($"Removido: {veiculos.Remove("ABC1D23")}");
if (args.Contains("--verificar"))
{
    Exigir(!veiculos.TryGetValue("ABC1D23", out _) && !veiculos.Remove("INEXISTENTE"), "Chave ausente");
    veiculos.Add("ABC1D23", "Hatch azul"); veiculos.Add("DEF4G56", "Hatch azul");
    Exigir(veiculos.Count == 2 && !veiculos.TryAdd("ABC1D23", "Outro"), "Valores repetidos, chaves únicas");
    bool lancou = false;
    try { veiculos.Add("ABC1D23", "Outro"); } catch (ArgumentException) { lancou = true; }
    Exigir(lancou && veiculos["ABC1D23"] == "Hatch azul", "Add duplicado preserva valor");
    Console.WriteLine("VERIFICAÇÃO OK");
}

static void Exigir(bool condicao, string caso)
{
    if (!condicao) throw new InvalidOperationException(caso);
}
