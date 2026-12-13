using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Quick Sort.");
    return;
}
int[] dados = [5, 1, 4, 2, 3];
Console.WriteLine("Quick Sort: Lomuto com pivô final");
Console.WriteLine("Inicial: " + string.Join(", ", dados));
List<(int Inicio, int Fim, int Posicao, int Pivo, int[] Valores)> registros = [];
var resultado = QuickSort(dados, aoParticionar: (inicio, fim, p, valores) => registros.Add((inicio, fim, p, valores[p], valores.ToArray())));
foreach (var registro in registros)
    Console.WriteLine($"Partição [{registro.Inicio}, {registro.Fim}], pivô {registro.Pivo} no índice {registro.Posicao}: " + string.Join(", ", registro.Valores));
Console.WriteLine("Final: " + string.Join(", ", dados));
Console.WriteLine("Comparações entre valores: " + resultado.Comparacoes);
Console.WriteLine("Trocas efetivas: " + resultado.Trocas);
Console.WriteLine("Partições: " + resultado.Particoes);
var ordenado = QuickSort([1, 2, 3, 4, 5]);
Console.WriteLine($"Já ordenado: {ordenado.Comparacoes} comparações; {ordenado.Particoes} partições.");
Console.WriteLine("Esta versão não é estável: [2A, 2B, 1] pode virar [1, 2B, 2A].");

// O observador recebe [inicio, fim], posição do pivô e array vivo; deve apenas ler.
static Estatisticas QuickSort<T>(T[] dados, IComparer<T>? comparador = null, Action<int, int, int, T[]>? aoParticionar = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    comparador ??= Comparer<T>.Default;
    long comparacoes = 0;
    long trocas = 0;
    int particoes = 0;
    Ordenar(0, dados.Length - 1);
    return new Estatisticas(comparacoes, trocas, particoes);

    void Ordenar(int inicio, int fim)
    {
        if (inicio >= fim) return;
        int p = Particionar(inicio, fim);
        Ordenar(inicio, p - 1);
        Ordenar(p + 1, fim);
    }

    int Particionar(int inicio, int fim)
    {
        T pivo = dados[fim];
        int limite = inicio;
        for (int j = inicio; j < fim; j++)
        {
            comparacoes++;
            if (comparador.Compare(dados[j], pivo) > 0)
                continue;
            Trocar(limite, j);
            limite++;
        }
        Trocar(limite, fim);
        particoes++;
        aoParticionar?.Invoke(inicio, fim, limite, dados);
        return limite;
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
    List<(int Inicio, int Fim, int P, int[] Valores)> etapas = [];
    var r = QuickSort(exemplo, aoParticionar: (a, b, p, atual) => etapas.Add((a, b, p, atual.ToArray())));
    Exigir(r == new Estatisticas(6, 4, 3) && etapas.Count == 3, "Contagens do carrossel.");
    (int A, int B, int P)[] intervalos = [(0, 4, 2), (0, 1, 1), (3, 4, 3)];
    int[][] valoresEsperados = [[1, 2, 3, 5, 4], [1, 2, 3, 5, 4], [1, 2, 3, 4, 5]];
    for (int i = 0; i < 3; i++)
        Exigir((etapas[i].Inicio, etapas[i].Fim, etapas[i].P) == intervalos[i] && etapas[i].Valores.SequenceEqual(valoresEsperados[i]), "Traço de partição divergente.");
    Exigir(QuickSort<int>([]) == new Estatisticas(0, 0, 0), "Vazio.");
    Exigir(QuickSort([7]) == new Estatisticas(0, 0, 0), "Unitário.");
    Exigir(QuickSort([1, 2, 3, 4, 5]) == new Estatisticas(10, 0, 4), "Ordenado e pivô final.");
    Exigir(QuickSort([2, 2, 2, 2, 2]) == new Estatisticas(10, 0, 4), "Iguais e partições degeneradas.");
    int[] extremos = [int.MaxValue, 0, int.MinValue, int.MaxValue];
    QuickSort(extremos);
    Exigir(extremos.SequenceEqual([int.MinValue, 0, int.MaxValue, int.MaxValue]), "Extremos de int.");
    var compararItens = Comparer<Item>.Create((a, b) => a.Valor.CompareTo(b.Valor));
    Item[] iguais = [new(2, 0), new(2, 1), new(1, 2)];
    QuickSort(iguais, compararItens);
    Exigir(iguais.Select(x => x.IndiceOriginal).SequenceEqual([2, 1, 0]), "Contraexemplo de instabilidade.");
    // 3.280 arrays numéricos e os mesmos casos com elementos identificados.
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
            var resultado = QuickSort(dados, aoParticionar: (inicio, fim, p, atual) =>
            {
                chamadas++;
                Exigir(inicio >= 0 && fim < tamanho && inicio < fim && p >= inicio && p <= fim, "Intervalo inválido.");
                int pivo = atual[p];
                Exigir(atual[inicio..p].All(x => x <= pivo), "Lado esquerdo viola o pivô.");
                Exigir(atual[(p + 1)..(fim + 1)].All(x => x > pivo), "Lado direito viola o pivô.");
                Exigir(pivo == referencia[p], "Pivô não ficou na posição final.");
            });
            Exigir(dados.SequenceEqual(referencia), "Divergência com Array.Sort.");
            Exigir(resultado.Comparacoes <= (long)tamanho * (tamanho - 1) / 2, "Comparações excessivas.");
            Exigir(resultado.Particoes <= Math.Max(0, tamanho - 1) && chamadas == resultado.Particoes, "Partições incorretas.");
            Item[] itens = original.Select((v, i) => new Item(v, i)).ToArray();
            var rItens = QuickSort(itens, compararItens);
            Exigir(itens.Select(x => x.Valor).SequenceEqual(referencia), "Valores de itens não ordenados.");
            Exigir(itens.Select(x => x.IndiceOriginal).Order().SequenceEqual(Enumerable.Range(0, tamanho)), "Identidade perdida ou duplicada.");
            Exigir(itens.All(x => original[x.IndiceOriginal] == x.Valor), "Identidade associada ao valor errado.");
            Exigir(rItens == resultado, "Comparador de itens alterou o traço por valor.");
        }
    }
    Random aleatorio = new(20261211);
    foreach (int tamanho in new[] { 8, 9, 17, 32, 63, 128 })
    {
        int[] dados = Enumerable.Range(0, tamanho).Select(_ => aleatorio.Next(-100, 101)).ToArray();
        int[] referencia = dados.Order().ToArray();
        QuickSort(dados);
        Exigir(dados.SequenceEqual(referencia), "Caso maior divergente.");
        int[] reverso = Enumerable.Range(0, tamanho).Reverse().ToArray();
        var pior = QuickSort(reverso);
        Exigir(reverso.SequenceEqual(Enumerable.Range(0, tamanho)) && pior.Comparacoes == (long)tamanho * (tamanho - 1) / 2, "Inverso com pivô final.");
    }
    try { QuickSort<int>(null!); }
    catch (ArgumentNullException) { return; }
    throw new InvalidOperationException("Array nulo deveria ser rejeitado.");
}

sealed record Estatisticas(long Comparacoes, long Trocas, int Particoes);
sealed record Item(int Valor, int IndiceOriginal);
