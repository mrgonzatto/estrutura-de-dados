var lista = new List<int> { 10, 20, 30 };
lista.Insert(1, 15);
lista.Remove(20);
Console.WriteLine($"List: {string.Join(", ", lista)}");
var ligada = new LinkedList<string>();
var entrada = ligada.AddLast("Entrada");
ligada.AddAfter(entrada, "Meio");
ligada.AddLast("Saída");
Console.WriteLine($"LinkedList: {string.Join(" -> ", ligada)}");
if (args.Contains("--verificar"))
{
    Exigir(lista.SequenceEqual(new[] { 10, 15, 30 }) && !lista.Remove(99), "Inserção, remoção e ausente");
    Exigir(ligada.First?.Next?.Value == "Meio" && ligada.Last?.Value == "Saída", "Ligações");
    ligada.Remove(entrada);
    Exigir(ligada.First?.Previous is null && ligada.Count == 2, "Remover primeiro nó");
    ligada.Clear();
    Exigir(ligada.First is null && ligada.Last is null, "Lista ligada vazia");
    Console.WriteLine("VERIFICAÇÃO OK");
}

static void Exigir(bool condicao, string caso)
{
    if (!condicao) throw new InvalidOperationException(caso);
}
