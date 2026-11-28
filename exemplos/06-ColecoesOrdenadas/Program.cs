var mapa = new SortedDictionary<int, string> { { 3, "C" }, { 1, "A" }, { 2, "B" } };
Console.WriteLine($"SortedDictionary: {string.Join(", ", mapa.Select(p => $"{p.Key}={p.Value}"))}");
var conjunto = new SortedSet<int> { 3, 1, 2, 2 };
Console.WriteLine($"SortedSet: {string.Join(", ", conjunto)}");
if (args.Contains("--verificar"))
{
    Exigir(mapa.Keys.SequenceEqual(new[] { 1, 2, 3 }), "Ordenação pelas chaves");
    Exigir(conjunto.SequenceEqual(new[] { 1, 2, 3 }) && !conjunto.Add(2), "Ordenação e unicidade");
    Exigir(!mapa.TryGetValue(99, out _) && !new SortedSet<int>().Any(), "Ausente e vazio");
    Console.WriteLine("VERIFICAÇÃO OK");
}

static void Exigir(bool condicao, string caso)
{
    if (!condicao) throw new InvalidOperationException(caso);
}
