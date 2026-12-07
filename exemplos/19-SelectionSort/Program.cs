using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Selection Sort.");
    return;
}
int[] dados = [5, 1, 4, 2, 3];
Console.WriteLine("Selection Sort: escolha do menor");
Console.WriteLine("Inicial: " + string.Join(", ", dados));
List<(int Passagem, int[] Valores)> registros = [];
var resultado = SelectionSort(dados, (passagem, valores) => registros.Add((passagem, valores.ToArray())));
foreach (var registro in registros)
    Console.WriteLine($"Após a passagem {registro.Passagem}: " + string.Join(", ", registro.Valores));
Console.WriteLine("Comparações: " + resultado.Comparacoes);
Console.WriteLine("Trocas: " + resultado.Trocas);
Console.WriteLine("Passagens: " + resultado.Passagens);
var ordenado = SelectionSort([1, 2, 3, 4, 5]);
Console.WriteLine($"Já ordenado: {ordenado.Comparacoes} comparações; {ordenado.Trocas} trocas.");
Console.WriteLine("Esta versão não é estável: [2A, 2B, 1] pode virar [1, 2B, 2A].");

// Observadores opcionais devem apenas ler o array recebido.
static Estatisticas SelectionSort(int[] dados, Action<int, int[]>? aoConcluirPassagem = null, Action<int, int>? aoTrocar = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    long comparacoes = 0;
    long trocas = 0;
    int passagens = 0;
    for (int i = 0; i < dados.Length - 1; i++)
    {
        int menor = i;
        for (int j = i + 1; j < dados.Length; j++)
        {
            comparacoes++;
            if (dados[j] < dados[menor]) menor = j;
        }
        if (menor != i)
        {
            (dados[i], dados[menor]) =
                (dados[menor], dados[i]);
            trocas++;
            aoTrocar?.Invoke(i, menor);
        }
        passagens++;
        aoConcluirPassagem?.Invoke(passagens, dados);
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
    var r = SelectionSort(exemplo, (_, valores) => passagens.Add(valores.ToArray()));
    Exigir(r == new Estatisticas(10, 4, 4), "Contagens do carrossel incorretas.");
    int[][] esperado = [[1, 5, 4, 2, 3], [1, 2, 4, 5, 3], [1, 2, 3, 5, 4], [1, 2, 3, 4, 5]];
    Exigir(passagens.Count == 4, "Quantidade de passagens incorreta.");
    for (int p = 0; p < 4; p++) Exigir(passagens[p].SequenceEqual(esperado[p]), "Passagem divergente do carrossel.");
    Exigir(SelectionSort([1, 2, 3, 4, 5]) == new Estatisticas(10, 0, 4), "Ordenado ainda exige todas as comparações.");
    Exigir(SelectionSort([5, 4, 3, 2, 1]) == new Estatisticas(10, 2, 4), "Caso inverso.");
    Exigir(SelectionSort([]) == new Estatisticas(0, 0, 0), "Vazio.");
    Exigir(SelectionSort([7]) == new Estatisticas(0, 0, 0), "Unitário.");
    int[] extremos = [int.MaxValue, 0, int.MinValue, int.MaxValue];
    SelectionSort(extremos);
    Exigir(extremos.SequenceEqual([int.MinValue, 0, int.MaxValue, int.MaxValue]), "Extremos de int.");
    // Contraexemplo de estabilidade: identidade A=0, B=1, valor 1=2.
    int[] repetidos = [2, 2, 1];
    int[] identidade = [0, 1, 2];
    SelectionSort(repetidos, aoTrocar: (a, b) => (identidade[a], identidade[b]) = (identidade[b], identidade[a]));
    Exigir(repetidos.SequenceEqual([1, 2, 2]) && identidade.SequenceEqual([2, 1, 0]), "Contraexemplo de instabilidade não reproduzido.");
    // 3.280 arrays: todos os tamanhos 0..7 sobre {-1,0,1}.
    for (int tamanho = 0; tamanho <= 7; tamanho++)
    {
        int quantidade = (int)Math.Pow(3, tamanho);
        for (int caso = 0; caso < quantidade; caso++)
        {
            int[] dados = new int[tamanho];
            int valor = caso;
            for (int i = 0; i < tamanho; i++) { dados[i] = valor % 3 - 1; valor /= 3; }
            int[] referencia = dados.ToArray();
            Array.Sort(referencia);
            int chamadas = 0;
            var resultado = SelectionSort(dados, (passagem, atual) =>
            {
                chamadas++;
                // Cada prefixo concluído deve coincidir com a referência independente.
                Exigir(atual.Take(passagem).SequenceEqual(referencia.Take(passagem)), "Prefixo não foi finalizado corretamente.");
            });
            Exigir(dados.SequenceEqual(referencia), "Divergência com Array.Sort.");
            Exigir(resultado.Comparacoes == (long)tamanho * (tamanho - 1) / 2, "Número de comparações incorreto.");
            Exigir(resultado.Trocas <= Math.Max(0, tamanho - 1), "Excesso de trocas.");
            Exigir(resultado.Passagens == Math.Max(0, tamanho - 1) && chamadas == resultado.Passagens, "Passagens incorretas.");
        }
    }
    try { SelectionSort(null!); }
    catch (ArgumentNullException) { return; }
    throw new InvalidOperationException("Array nulo deveria ser rejeitado.");
}

sealed record Estatisticas(long Comparacoes, long Trocas, int Passagens);
