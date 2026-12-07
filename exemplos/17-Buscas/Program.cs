using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Busca linear e binária.");
    return;
}
int[] dados = [4, 9, 15, 23, 31, 42, 56];
int alvo = 42;
List<int> linear = [];
List<int> binaria = [];
int indiceLinear = BuscaLinear(dados, alvo, linear.Add);
int indiceBinaria = BuscaBinaria(dados, alvo, binaria.Add);
Console.WriteLine("Busca linear e binária");
Console.WriteLine("Dados ordenados: " + string.Join(", ", dados));
Console.WriteLine("Alvo: " + alvo);
Console.WriteLine($"Linear: índice {indiceLinear}; posições consultadas: {linear.Count}");
Console.WriteLine("Valores consultados: " + string.Join(" -> ", linear.Select(i => dados[i])));
Console.WriteLine($"Binária: índice {indiceBinaria}; posições consultadas: {binaria.Count}");
Console.WriteLine("Valores consultados: " + string.Join(" -> ", binaria.Select(i => dados[i])));
Console.WriteLine($"Alvo 30 ausente: linear={BuscaLinear(dados, 30)}; binária={BuscaBinaria(dados, 30)}");

static int BuscaLinear(int[] dados, int alvo, Action<int>? aoConsultar = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    for (int i = 0; i < dados.Length; i++)
    {
        aoConsultar?.Invoke(i);
        if (dados[i] == alvo) return i;
    }
    return -1;
}

// Pré-condição: dados em ordem crescente (não decrescente).
// Não ordena nem valida a ordenação a cada busca, para preservar O(log n).
static int BuscaBinaria(int[] dados, int alvo, Action<int>? aoConsultar = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    int esquerda = 0;
    int direita = dados.Length - 1;
    while (esquerda <= direita)
    {
        int meio = esquerda + (direita - esquerda) / 2;
        aoConsultar?.Invoke(meio);
        if (dados[meio] == alvo) return meio;
        if (dados[meio] < alvo)
            esquerda = meio + 1;
        else
            direita = meio - 1;
    }
    return -1;
}

static void Verificar()
{
    static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao) throw new InvalidOperationException(mensagem);
    }
    static void RejeitarNulo(Action acao)
    {
        try { acao(); }
        catch (ArgumentNullException) { return; }
        throw new InvalidOperationException("Array nulo deveria ser rejeitado.");
    }
    int[] g = [4, 9, 15, 23, 31, 42, 56];
    List<int> linear = [];
    List<int> binaria = [];
    Exigir(BuscaLinear(g, 42, linear.Add) == 5 && linear.SequenceEqual([0, 1, 2, 3, 4, 5]), "Traço linear divergente do carrossel.");
    Exigir(BuscaBinaria(g, 42, binaria.Add) == 5 && binaria.SequenceEqual([3, 5]), "Traço binário divergente do carrossel.");
    Exigir(BuscaLinear([23, 4, 42, 9, 15], 42) == 2, "Linear em dados desordenados.");
    Exigir(BuscaLinear([], 1) == -1 && BuscaBinaria([], 1) == -1, "Array vazio.");
    Exigir(BuscaLinear([7], 7) == 0 && BuscaBinaria([7], 7) == 0 && BuscaBinaria([7], 8) == -1, "Array unitário.");
    int[] extremos = [int.MinValue, -1, 0, 1, int.MaxValue];
    foreach (int alvo in extremos) Exigir(BuscaBinaria(extremos, alvo) == Array.IndexOf(extremos, alvo), "Limites de int.");
    Exigir(BuscaLinear([2, 2, 2, 2], 2) == 0, "Linear deve retornar a primeira ocorrência.");
    Exigir(BuscaBinaria([2, 2, 2, 2], 2) == 1, "Binária pode retornar uma ocorrência intermediária.");
    Random aleatorio = new(20261203);
    // Referência independente: Array.IndexOf. Binária pode escolher outro índice válido em empates.
    for (int tamanho = 0; tamanho <= 64; tamanho++)
    {
        int[] dados = Enumerable.Range(0, tamanho).Select(_ => aleatorio.Next(-10, 21)).Order().ToArray();
        int[] original = dados.ToArray();
        int limite = 0;
        for (int restante = tamanho; restante > 0; restante /= 2) limite++;
        for (int alvo = -11; alvo <= 21; alvo++)
        {
            int esperado = Array.IndexOf(dados, alvo);
            int consultasLinear = 0;
            int consultasBinaria = 0;
            int l = BuscaLinear(dados, alvo, _ => consultasLinear++);
            int b = BuscaBinaria(dados, alvo, _ => consultasBinaria++);
            Exigir(l == esperado, "Linear divergiu de Array.IndexOf.");
            Exigir(consultasLinear == (esperado < 0 ? tamanho : esperado + 1), "Contagem linear incorreta.");
            Exigir(esperado < 0 ? b == -1 : (uint)b < (uint)tamanho && dados[b] == alvo, "Resultado binário inválido.");
            Exigir(consultasBinaria <= limite, "Binária excedeu limite logarítmico de consultas.");
        }
        Exigir(dados.SequenceEqual(original), "Uma busca alterou os dados.");
    }
    RejeitarNulo(() => BuscaLinear(null!, 1));
    RejeitarNulo(() => BuscaBinaria(null!, 1));
}
