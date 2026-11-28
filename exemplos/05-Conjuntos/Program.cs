var a = new HashSet<int> { 1, 2, 3 };
var b = new HashSet<int> { 3, 4 };
Console.WriteLine($"Adicionar 2 novamente: {a.Add(2)}");
Console.WriteLine($"União: {string.Join(", ", a.Union(b).Order())}");
Console.WriteLine($"Interseção: {string.Join(", ", a.Intersect(b).Order())}");
if (args.Contains("--verificar"))
{
    Exigir(a.Count == 3 && a.Contains(2), "Unicidade");
    Exigir(a.Union(b).ToHashSet().SetEquals(new[] { 1, 2, 3, 4 }), "União");
    Exigir(a.Intersect(b).Single() == 3 && a.Except(b).ToHashSet().SetEquals(new[] { 1, 2 }), "Interseção e diferença");
    Exigir(!new HashSet<int>().Remove(1), "Conjunto vazio");
    Console.WriteLine("VERIFICAÇÃO OK");
}

static void Exigir(bool condicao, string caso)
{
    if (!condicao) throw new InvalidOperationException(caso);
}
