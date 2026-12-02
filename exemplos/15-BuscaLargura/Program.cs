using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
int[][] grafo = [[1, 2], [0, 2], [0, 1, 3], [2, 4], [3]];
char[] nomes = ['A', 'B', 'C', 'D', 'E'];
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Busca em largura (BFS).");
    return;
}
var resultado = Buscar(grafo, 0);
Console.WriteLine("Busca em largura (BFS), partindo de A");
Console.WriteLine("Ordem: " + string.Join(" -> ", resultado.Ordem.Select(v => nomes[v])));
Console.WriteLine("Distâncias: " + string.Join(", ", Enumerable.Range(0, nomes.Length).Select(v => $"{nomes[v]}={resultado.Distancia[v]}")));
Console.WriteLine("Caminho de A até E: " + string.Join(" -> ", Caminho(resultado, 4).Select(v => nomes[v])));
Console.WriteLine("Quantidade de arestas: " + resultado.Distancia[4]);

static Resultado Buscar(int[][] grafo, int inicio)
{
    ArgumentNullException.ThrowIfNull(grafo);
    if ((uint)inicio >= (uint)grafo.Length) throw new ArgumentOutOfRangeException(nameof(inicio));
    foreach (int[] adjacentes in grafo)
    {
        if (adjacentes is null) throw new ArgumentException("Lista nula.", nameof(grafo));
        foreach (int v in adjacentes)
            if ((uint)v >= (uint)grafo.Length) throw new ArgumentException("Vizinho inválido.", nameof(grafo));
    }
    bool[] visitado = new bool[grafo.Length];
    int[] distancia = Enumerable.Repeat(-1, grafo.Length).ToArray();
    int[] pai = Enumerable.Repeat(-1, grafo.Length).ToArray();
    List<int> ordem = [];
    Queue<int> fila = new();
    visitado[inicio] = true;
    distancia[inicio] = 0;
    fila.Enqueue(inicio);
    while (fila.Count > 0)
    {
        int atual = fila.Dequeue();
        ordem.Add(atual);
        foreach (int vizinho in grafo[atual])
        {
            if (visitado[vizinho]) continue;
            visitado[vizinho] = true;
            distancia[vizinho] = distancia[atual] + 1;
            pai[vizinho] = atual;
            fila.Enqueue(vizinho);
        }
    }
    return new Resultado(inicio, ordem.ToArray(), distancia, pai);
}

static int[] Caminho(Resultado resultado, int destino)
{
    if ((uint)destino >= (uint)resultado.Distancia.Length) throw new ArgumentOutOfRangeException(nameof(destino));
    if (resultado.Distancia[destino] < 0) return [];
    List<int> caminho = [];
    for (int atual = destino; atual != -1; atual = resultado.Pai[atual]) caminho.Add(atual);
    caminho.Reverse();
    return caminho.ToArray();
}

static void Verificar()
{
    static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao) throw new InvalidOperationException(mensagem);
    }
    static void Rejeitar<T>(Action acao) where T : Exception
    {
        try { acao(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Era esperada {typeof(T).Name}.");
    }
    int[][] g = [[1, 2], [0, 2], [0, 1, 3], [2, 4], [3]];
    var r = Buscar(g, 0);
    Exigir(r.Ordem.SequenceEqual([0, 1, 2, 3, 4]), "Ordem A–E incorreta.");
    Exigir(r.Distancia.SequenceEqual([0, 1, 1, 2, 3]), "Distâncias incorretas.");
    Exigir(Caminho(r, 4).SequenceEqual([0, 2, 3, 4]), "Caminho mínimo incorreto.");
    Exigir(Caminho(r, 0).SequenceEqual([0]), "Origem deve ter caminho unitário.");
    Exigir(r.Ordem.Distinct().Count() == 5, "Ciclo causou repetição.");
    // Todas as origens: referência independente por Floyd–Warshall.
    int[,] referencia = new int[5, 5];
    for (int i = 0; i < 5; i++)
        for (int j = 0; j < 5; j++) referencia[i, j] = i == j ? 0 : g[i].Contains(j) ? 1 : 99;
    for (int k = 0; k < 5; k++)
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++) referencia[i, j] = Math.Min(referencia[i, j], referencia[i, k] + referencia[k, j]);
    for (int origem = 0; origem < 5; origem++)
    {
        var busca = Buscar(g, origem);
        for (int destino = 0; destino < 5; destino++)
        {
            Exigir(busca.Distancia[destino] == referencia[origem, destino], "Divergência com referência independente.");
            int[] caminho = Caminho(busca, destino);
            Exigir(caminho[0] == origem && caminho[^1] == destino && caminho.Length - 1 == referencia[origem, destino], "Caminho inválido.");
            for (int p = 1; p < caminho.Length; p++) Exigir(g[caminho[p - 1]].Contains(caminho[p]), "Caminho contém aresta inexistente.");
        }
    }
    var isolado = Buscar([[]], 0);
    Exigir(isolado.Ordem.SequenceEqual([0]) && isolado.Distancia[0] == 0, "Vértice isolado.");
    var desconexo = Buscar([[1], [0], []], 0);
    Exigir(desconexo.Distancia.SequenceEqual([0, 1, -1]) && Caminho(desconexo, 2).Length == 0, "Inalcançável.");
    var repetido = Buscar([[0, 1, 1], [0]], 0);
    Exigir(repetido.Ordem.SequenceEqual([0, 1]), "Laço ou aresta duplicada.");
    Exigir(Buscar([[1], []], 1).Distancia.SequenceEqual([-1, 0]), "Direção da aresta.");
    // Empate: a ordem dos vizinhos escolhe um dos caminhos mínimos válidos.
    var empate = Buscar([[2, 1], [3], [3], []], 0);
    Exigir(Caminho(empate, 3).SequenceEqual([0, 2, 3]), "Desempate por adjacência.");
    Rejeitar<ArgumentOutOfRangeException>(() => Buscar([], 0));
    Rejeitar<ArgumentOutOfRangeException>(() => Buscar(g, -1));
    Rejeitar<ArgumentOutOfRangeException>(() => Buscar(g, 5));
    Rejeitar<ArgumentException>(() => Buscar([[2]], 0));
    Rejeitar<ArgumentOutOfRangeException>(() => Caminho(r, 5));
}

sealed record Resultado(int Inicio, int[] Ordem, int[] Distancia, int[] Pai);
