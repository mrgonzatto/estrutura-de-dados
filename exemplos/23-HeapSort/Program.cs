using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Heap Sort.");
    return;
}
int[] dados = [5, 1, 4, 2, 3];
Console.WriteLine("Heap Sort: heap máximo e extrações");
Console.WriteLine("Inicial: " + string.Join(", ", dados));
List<(int Ativos, int[] Valores)> registros = [];
var resultado = HeapSort(dados, aoConcluirEtapa: (ativos, valores) => registros.Add((ativos, valores.ToArray())));
for (int etapa = 0; etapa < registros.Count; etapa++)
{
    var registro = registros[etapa];
    string titulo = etapa == 0 ? "Heap máximo" : $"Após extração {etapa} (heap={registro.Ativos})";
    Console.WriteLine(titulo + ": " + string.Join(", ", registro.Valores));
}
Console.WriteLine("Comparações entre valores: " + resultado.Comparacoes);
Console.WriteLine("Trocas efetivas: " + resultado.Trocas);
Console.WriteLine("Extrações: " + resultado.Extracoes);
Console.WriteLine("Esta versão é iterativa e não é estável.");

// Observador recebe o tamanho do heap ativo e o array vivo; deve apenas ler.
static Estatisticas HeapSort<T>(T[] dados, IComparer<T>? comparador = null, Action<int, T[]>? aoConcluirEtapa = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    comparador ??= Comparer<T>.Default;
    long comparacoes = 0;
    long trocas = 0;
    int extracoes = 0;
    for (int i = dados.Length / 2 - 1; i >= 0; i--)
        Descer(i, dados.Length);
    aoConcluirEtapa?.Invoke(dados.Length, dados);
    for (int fim = dados.Length - 1; fim > 0; fim--)
    {
        Trocar(0, fim);
        Descer(0, fim);
        extracoes++;
        aoConcluirEtapa?.Invoke(fim, dados);
    }
    return new Estatisticas(comparacoes, trocas, extracoes);

    void Descer(int raiz, int tamanho)
    {
        // Só calcula índices de filhos para nós internos, evitando overflow de 2*raiz+1.
        while (raiz < tamanho / 2)
        {
            int filho = 2 * raiz + 1;
            if (filho + 1 < tamanho)
            {
                comparacoes++;
                if (comparador.Compare(dados[filho + 1], dados[filho]) > 0) filho++;
            }
            comparacoes++;
            if (comparador.Compare(dados[filho], dados[raiz]) <= 0) return;
            Trocar(raiz, filho);
            raiz = filho;
        }
    }

    void Trocar(int a, int b)
    {
        if (a == b) return;
        (dados[a], dados[b]) = (dados[b], dados[a]);
        trocas++;
    }
}

static void Verificar()
{
    static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao) throw new InvalidOperationException(mensagem);
    }
    int[] exemplo = [5, 1, 4, 2, 3];
    List<(int Ativos, int[] Valores)> etapas = [];
    var r = HeapSort(exemplo, aoConcluirEtapa: (ativos, atual) => etapas.Add((ativos, atual.ToArray())));
    Exigir(r == new Estatisticas(9, 8, 4) && etapas.Count == 5, "Contagens do carrossel.");
    int[][] esperado = [[5, 3, 4, 2, 1], [4, 3, 1, 2, 5], [3, 2, 1, 4, 5], [2, 1, 3, 4, 5], [1, 2, 3, 4, 5]];
    for (int i = 0; i < 5; i++) Exigir(etapas[i].Ativos == 5 - i && etapas[i].Valores.SequenceEqual(esperado[i]), "Traço do carrossel divergente.");
    Exigir(HeapSort<int>([]) == new Estatisticas(0, 0, 0), "Vazio.");
    Exigir(HeapSort([7]) == new Estatisticas(0, 0, 0), "Unitário.");
    int[] extremos = [int.MaxValue, 0, int.MinValue, int.MaxValue];
    HeapSort(extremos);
    Exigir(extremos.SequenceEqual([int.MinValue, 0, int.MaxValue, int.MaxValue]), "Extremos de int.");
    var compararItens = Comparer<Item>.Create((a, b) => a.Valor.CompareTo(b.Valor));
    Item[] iguais = [new(2, 0), new(2, 1), new(1, 2)];
    HeapSort(iguais, compararItens);
    Exigir(iguais.Select(x => x.IndiceOriginal).SequenceEqual([2, 1, 0]), "Contraexemplo de instabilidade.");
    // 3.280 arrays e os mesmos casos com elementos identificados.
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
            var resultado = HeapSort(dados, aoConcluirEtapa: (ativos, atual) =>
            {
                chamadas++;
                Exigir(ativos >= 0 && ativos <= tamanho, "Tamanho ativo inválido.");
                for (int filho = 1; filho < ativos; filho++) Exigir(atual[(filho - 1) / 2] >= atual[filho], "Heap máximo inválido.");
                Exigir(atual[ativos..].SequenceEqual(referencia[ativos..]), "Sufixo ordenado incorreto.");
                if (ativos > 0 && ativos < tamanho) Exigir(atual.Take(ativos).All(x => x <= atual[ativos]), "Heap ativo excedeu o sufixo.");
            });
            Exigir(dados.SequenceEqual(referencia), "Divergência com Array.Sort.");
            Exigir(resultado.Extracoes == Math.Max(0, tamanho - 1) && chamadas == resultado.Extracoes + 1, "Quantidade de etapas.");
            Item[] itens = original.Select((v, i) => new Item(v, i)).ToArray();
            var rItens = HeapSort(itens, compararItens);
            Exigir(itens.Select(x => x.Valor).SequenceEqual(referencia), "Itens não ordenados.");
            Exigir(itens.Select(x => x.IndiceOriginal).Order().SequenceEqual(Enumerable.Range(0, tamanho)), "Identidade perdida.");
            Exigir(itens.All(x => original[x.IndiceOriginal] == x.Valor) && rItens == resultado, "Identidade ou métricas divergentes.");
        }
    }
    Random aleatorio = new(20261213);
    foreach (int tamanho in new[] { 8, 9, 17, 32, 63, 128 })
    {
        foreach (int[] dados in new[]
        {
            Enumerable.Range(0, tamanho).ToArray(),
            Enumerable.Range(0, tamanho).Reverse().ToArray(),
            Enumerable.Repeat(2, tamanho).ToArray(),
            Enumerable.Range(0, tamanho).Select(_ => aleatorio.Next(-100, 101)).ToArray()
        })
        {
            int[] referencia = dados.Order().ToArray();
            HeapSort(dados);
            Exigir(dados.SequenceEqual(referencia), "Caso maior divergente.");
        }
    }
    try { HeapSort<int>(null!); }
    catch (ArgumentNullException) { return; }
    throw new InvalidOperationException("Array nulo deveria ser rejeitado.");
}

sealed record Estatisticas(long Comparacoes, long Trocas, int Extracoes);
sealed record Item(int Valor, int IndiceOriginal);
