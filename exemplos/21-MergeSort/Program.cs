using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Merge Sort.");
    return;
}
int[] dados = [5, 1, 4, 2, 3];
Console.WriteLine("Merge Sort: dividir e intercalar");
Console.WriteLine("Inicial: " + string.Join(", ", dados));
List<(int Inicio, int Fim, int[] Valores)> registros = [];
var resultado = MergeSort(dados, aoIntercalar: (inicio, fim, valores) => registros.Add((inicio, fim, valores[inicio..fim])));
foreach (var registro in registros)
    Console.WriteLine($"Intercalação [{registro.Inicio}, {registro.Fim}): " + string.Join(", ", registro.Valores));
Console.WriteLine("Final: " + string.Join(", ", dados));
Console.WriteLine("Comparações entre valores: " + resultado.Comparacoes);
Console.WriteLine("Intercalações: " + resultado.Intercalacoes);
Console.WriteLine("Estável: empate escolhe a metade esquerda.");

// O observador recebe o intervalo [inicio, fim) já ordenado e o array vivo; deve apenas ler.
static Estatisticas MergeSort<T>(T[] dados, IComparer<T>? comparador = null, Action<int, int, T[]>? aoIntercalar = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    if (dados.Length <= 1) return new Estatisticas(0, 0);
    comparador ??= Comparer<T>.Default;
    T[] auxiliar = new T[dados.Length];
    long comparacoes = 0;
    int intercalacoes = 0;
    Ordenar(0, dados.Length);
    return new Estatisticas(comparacoes, intercalacoes);

    void Ordenar(int inicio, int fim)
    {
        if (fim - inicio <= 1) return;
        int meio = inicio + (fim - inicio) / 2;
        Ordenar(inicio, meio);
        Ordenar(meio, fim);
        Intercalar(inicio, meio, fim);
    }

    void Intercalar(int inicio, int meio, int fim)
    {
        int i = inicio, j = meio, k = inicio;
        while (i < meio && j < fim)
        {
            comparacoes++;
            if (comparador.Compare(dados[i], dados[j]) <= 0)
                auxiliar[k++] = dados[i++];
            else
                auxiliar[k++] = dados[j++];
        }
        while (i < meio) auxiliar[k++] = dados[i++];
        while (j < fim) auxiliar[k++] = dados[j++];
        Array.Copy(auxiliar, inicio, dados, inicio, fim - inicio);
        intercalacoes++;
        aoIntercalar?.Invoke(inicio, fim, dados);
    }
}

static void Verificar()
{
    static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao) throw new InvalidOperationException(mensagem);
    }
    static long LimiteComparacoes(int n)
    {
        if (n <= 1) return 0;
        int esquerda = n / 2;
        return LimiteComparacoes(esquerda) + LimiteComparacoes(n - esquerda) + n - 1;
    }
    int[] exemplo = [5, 1, 4, 2, 3];
    List<(int Inicio, int Fim, int[] Valores)> etapas = [];
    var r = MergeSort(exemplo, aoIntercalar: (a, b, atual) => etapas.Add((a, b, atual[a..b])));
    Exigir(r == new Estatisticas(8, 4) && etapas.Count == 4, "Contagens do carrossel.");
    int[][] valoresEsperados = [[1, 5], [2, 3], [2, 3, 4], [1, 2, 3, 4, 5]];
    (int Inicio, int Fim)[] intervalosEsperados = [(0, 2), (3, 5), (2, 5), (0, 5)];
    for (int p = 0; p < 4; p++)
        Exigir((etapas[p].Inicio, etapas[p].Fim) == intervalosEsperados[p] && etapas[p].Valores.SequenceEqual(valoresEsperados[p]), "Traço de intercalação incorreto.");
    Exigir(MergeSort<int>([]) == new Estatisticas(0, 0), "Vazio.");
    Exigir(MergeSort([7]) == new Estatisticas(0, 0), "Unitário.");
    Exigir(MergeSort([1, 2, 3, 4, 5]) == new Estatisticas(5, 4), "Entrada ordenada.");
    int[] inverso = [5, 4, 3, 2, 1];
    MergeSort(inverso);
    Exigir(inverso.SequenceEqual([1, 2, 3, 4, 5]), "Inverso.");
    int[] extremos = [int.MaxValue, 0, int.MinValue, int.MaxValue];
    MergeSort(extremos);
    Exigir(extremos.SequenceEqual([int.MinValue, 0, int.MaxValue, int.MaxValue]), "Extremos de int.");
    var compararItens = Comparer<Item>.Create((a, b) => a.Valor.CompareTo(b.Valor));
    Item[] iguais = [new(2, 0), new(2, 1), new(1, 2)];
    MergeSort(iguais, compararItens);
    Exigir(iguais.Select(x => x.IndiceOriginal).SequenceEqual([2, 0, 1]), "Estabilidade de 2A,2B,1.");
    // Mesmo algoritmo genérico para int e itens com identidade; 3.280 arrays por tipo.
    for (int tamanho = 0; tamanho <= 7; tamanho++)
    {
        int quantidade = (int)Math.Pow(3, tamanho);
        for (int caso = 0; caso < quantidade; caso++)
        {
            int[] dados = new int[tamanho];
            int valor = caso;
            for (int i = 0; i < tamanho; i++) { dados[i] = valor % 3 - 1; valor /= 3; }
            int[] original = dados.ToArray();
            int[] referencia = dados.ToArray();
            Array.Sort(referencia);
            int chamadas = 0;
            var resultado = MergeSort(dados, aoIntercalar: (inicio, fim, atual) =>
            {
                chamadas++;
                Exigir(inicio >= 0 && fim <= tamanho && fim - inicio >= 2, "Intervalo inválido.");
                Exigir(atual[inicio..fim].SequenceEqual(original[inicio..fim].Order()), "Intervalo não foi ordenado corretamente.");
            });
            Exigir(dados.SequenceEqual(referencia), "Divergência com Array.Sort.");
            Exigir(resultado.Comparacoes <= LimiteComparacoes(tamanho), "Excesso de comparações.");
            Exigir(resultado.Intercalacoes == Math.Max(0, tamanho - 1) && chamadas == resultado.Intercalacoes, "Quantidade de intercalações.");
            Item[] itens = original.Select((v, i) => new Item(v, i)).ToArray();
            Item[] referenciaEstavel = itens.OrderBy(x => x.Valor).ThenBy(x => x.IndiceOriginal).ToArray();
            var rItens = MergeSort(itens, compararItens);
            Exigir(itens.SequenceEqual(referenciaEstavel), "Instabilidade ou perda de identidade.");
            Exigir(rItens == resultado, "O comparador de itens alterou o traço por valor.");
        }
    }
    // Comprimentos ímpares e maiores do que os casos exaustivos.
    Random aleatorio = new(20261207);
    foreach (int tamanho in new[] { 8, 9, 17, 32, 63, 128 })
    {
        int[] dados = Enumerable.Range(0, tamanho).Select(_ => aleatorio.Next(-100, 101)).ToArray();
        int[] referencia = dados.Order().ToArray();
        MergeSort(dados);
        Exigir(dados.SequenceEqual(referencia), "Caso maior divergente.");
    }
    try { MergeSort<int>(null!); }
    catch (ArgumentNullException) { return; }
    throw new InvalidOperationException("Array nulo deveria ser rejeitado.");
}

sealed record Estatisticas(long Comparacoes, int Intercalacoes);
sealed record Item(int Valor, int IndiceOriginal);
