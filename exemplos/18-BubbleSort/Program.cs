using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Bubble Sort.");
    return;
}
int[] dados = [5, 1, 4, 2, 3];
Console.WriteLine("Bubble Sort com parada antecipada");
Console.WriteLine("Inicial: " + string.Join(", ", dados));
List<(int Passagem, int[] Valores)> registros = [];
var resultado = BubbleSort(dados, (passagem, valores) => registros.Add((passagem, valores.ToArray())));
foreach (var registro in registros)
    Console.WriteLine($"Após a passagem {registro.Passagem}: " + string.Join(", ", registro.Valores));
Console.WriteLine("Final: " + string.Join(", ", dados));
Console.WriteLine("Comparações: " + resultado.Comparacoes);
Console.WriteLine("Trocas: " + resultado.Trocas);
Console.WriteLine("Passagens: " + resultado.Passagens);
var ordenado = BubbleSort([1, 2, 3, 4, 5]);
Console.WriteLine($"Já ordenado: {ordenado.Comparacoes} comparações; {ordenado.Trocas} trocas; {ordenado.Passagens} passagem.");

// Os callbacks opcionais são instrumentação didática; não fazem parte do núcleo.
static Estatisticas BubbleSort(int[] dados, Action<int, int[]>? aoConcluirPassagem = null, Action<int>? aoTrocar = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    long comparacoes = 0;
    long trocas = 0;
    int passagens = 0;
    for (int fim = dados.Length - 1; fim > 0; fim--)
    {
        passagens++;
        bool trocou = false;
        for (int i = 0; i < fim; i++)
        {
            comparacoes++;
            if (dados[i] <= dados[i + 1]) continue;
            (dados[i], dados[i + 1]) =
                (dados[i + 1], dados[i]);
            trocas++;
            trocou = true;
            aoTrocar?.Invoke(i);
        }
        aoConcluirPassagem?.Invoke(passagens, dados);
        if (!trocou) break;
    }
    return new Estatisticas(comparacoes, trocas, passagens);
}

static void Verificar()
{
    static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao) throw new InvalidOperationException(mensagem);
    }
    int[] exemplo = [5, 1, 4, 2, 3];
    List<int[]> passagens = [];
    var r = BubbleSort(exemplo, (_, valores) => passagens.Add(valores.ToArray()));
    Exigir(r == new Estatisticas(9, 6, 3), "Contagens do carrossel incorretas.");
    Exigir(passagens.Count == 3 && passagens[0].SequenceEqual([1, 4, 2, 3, 5]) && passagens[1].SequenceEqual([1, 2, 3, 4, 5]) && passagens[2].SequenceEqual([1, 2, 3, 4, 5]), "Passagens do carrossel incorretas.");
    Exigir(BubbleSort([1, 2, 3, 4, 5]) == new Estatisticas(4, 0, 1), "Parada antecipada.");
    Exigir(BubbleSort([5, 4, 3, 2, 1]) == new Estatisticas(10, 10, 4), "Caso inverso.");
    Exigir(BubbleSort([]) == new Estatisticas(0, 0, 0), "Vazio.");
    Exigir(BubbleSort([7]) == new Estatisticas(0, 0, 0), "Unitário.");
    int[] extremos = [int.MaxValue, 0, int.MinValue, int.MaxValue];
    BubbleSort(extremos);
    Exigir(extremos.SequenceEqual([int.MinValue, 0, int.MaxValue, int.MaxValue]), "Extremos de int.");
    // Todos os arrays de tamanhos 0..7 sobre o alfabeto {-1, 0, 1}: 3.280 casos.
    for (int tamanho = 0; tamanho <= 7; tamanho++)
    {
        int quantidade = (int)Math.Pow(3, tamanho);
        for (int caso = 0; caso < quantidade; caso++)
        {
            int[] dados = new int[tamanho];
            int valor = caso;
            for (int i = 0; i < tamanho; i++) { dados[i] = valor % 3 - 1; valor /= 3; }
            int[] original = dados.ToArray();
            int[] esperado = dados.ToArray();
            Array.Sort(esperado);
            // Rastreia identidades originais usando exatamente os eventos de troca do algoritmo.
            int[] identidades = Enumerable.Range(0, tamanho).ToArray();
            long eventos = 0;
            long inversoes = 0;
            for (int i = 0; i < tamanho; i++)
                for (int j = i + 1; j < tamanho; j++) if (original[i] > original[j]) inversoes++;
            var resultado = BubbleSort(dados, aoTrocar: i =>
            {
                (identidades[i], identidades[i + 1]) = (identidades[i + 1], identidades[i]);
                eventos++;
            });
            Exigir(dados.SequenceEqual(esperado), "Divergência com Array.Sort.");
            Exigir(resultado.Trocas == inversoes && eventos == inversoes, "Trocas devem coincidir com inversões.");
            Exigir(resultado.Comparacoes <= (long)tamanho * (tamanho - 1) / 2, "Excesso de comparações.");
            Exigir(resultado.Passagens <= Math.Max(0, tamanho - 1), "Excesso de passagens.");
            for (int i = 0; i < tamanho; i++)
            {
                Exigir(dados[i] == original[identidades[i]], "Rastreio de identidades divergente.");
                if (i > 0 && dados[i - 1] == dados[i]) Exigir(identidades[i - 1] < identidades[i], "Instabilidade entre valores iguais.");
            }
            if (inversoes == 0) Exigir(resultado.Comparacoes == Math.Max(0, tamanho - 1), "Melhor caso incorreto.");
        }
    }
    try { BubbleSort(null!); }
    catch (ArgumentNullException) { return; }
    throw new InvalidOperationException("Array nulo deveria ser rejeitado.");
}

sealed record Estatisticas(long Comparacoes, long Trocas, int Passagens);
