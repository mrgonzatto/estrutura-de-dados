using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
int[][] grafo = [[1, 2], [0, 2], [0, 1, 3], [2, 4], [3]];
char[] nomes = ['A', 'B', 'C', 'D', 'E'];
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Busca em profundidade (DFS).");
    return;
}
var resultado = Percorrer(grafo, 0);
Console.WriteLine("Busca em profundidade (DFS), partindo de A");
Console.WriteLine("Descoberta: " + string.Join(" -> ", resultado.Ordem.Select(v => nomes[v])));
Console.WriteLine("Finalização: " + string.Join(" -> ", resultado.Finalizacao.Select(v => nomes[v])));
int[] caminho = Caminho(resultado, 4);
Console.WriteLine("Caminho da DFS de A até E: " + string.Join(" -> ", caminho.Select(v => nomes[v])));
Console.WriteLine("Arestas no caminho da DFS: " + (caminho.Length - 1));
Console.WriteLine("DFS não garante o caminho com menos arestas.");

static Resultado Percorrer(int[][] grafo, int inicio)
{
    ArgumentNullException.ThrowIfNull(grafo);
    if ((uint)inicio >= (uint)grafo.Length) throw new ArgumentOutOfRangeException(nameof(inicio));
    foreach (int[] adjacentes in grafo)
    {
        if (adjacentes is null) throw new ArgumentException("Lista nula.", nameof(grafo));
        foreach (int vizinho in adjacentes)
            if ((uint)vizinho >= (uint)grafo.Length) throw new ArgumentException("Vizinho inválido.", nameof(grafo));
    }
    bool[] visitado = new bool[grafo.Length];
    int[] pai = Enumerable.Repeat(-1, grafo.Length).ToArray();
    List<int> ordem = [];
    List<int> finalizacao = [];
    Visitar(inicio);
    return new Resultado(inicio, ordem.ToArray(), finalizacao.ToArray(), visitado, pai);

    void Visitar(int atual)
    {
        visitado[atual] = true;
        ordem.Add(atual);
        foreach (int vizinho in grafo[atual])
        {
            if (visitado[vizinho]) continue;
            pai[vizinho] = atual;
            Visitar(vizinho);
        }
        finalizacao.Add(atual);
    }
}

static int[] Caminho(Resultado resultado, int destino)
{
    if ((uint)destino >= (uint)resultado.Visitado.Length) throw new ArgumentOutOfRangeException(nameof(destino));
    if (!resultado.Visitado[destino]) return [];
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
    var r = Percorrer(g, 0);
    Exigir(r.Ordem.SequenceEqual([0, 1, 2, 3, 4]), "Descoberta incorreta.");
    Exigir(r.Finalizacao.SequenceEqual([4, 3, 2, 1, 0]), "Finalização incorreta.");
    Exigir(Caminho(r, 4).SequenceEqual([0, 1, 2, 3, 4]), "Árvore DFS incorreta.");
    Exigir(Caminho(r, 0).SequenceEqual([0]), "Origem igual ao destino.");
    // Fecho transitivo independente: alcance por Warshall para todas as origens.
    bool[,] alcance = new bool[5, 5];
    for (int i = 0; i < 5; i++)
        for (int j = 0; j < 5; j++) alcance[i, j] = i == j || g[i].Contains(j);
    for (int k = 0; k < 5; k++)
        for (int i = 0; i < 5; i++)
            for (int j = 0; j < 5; j++) alcance[i, j] |= alcance[i, k] && alcance[k, j];
    for (int origem = 0; origem < 5; origem++)
    {
        var busca = Percorrer(g, origem);
        Exigir(busca.Ordem.Distinct().Count() == busca.Ordem.Length, "Descoberta repetida.");
        Exigir(busca.Finalizacao.Distinct().Count() == busca.Ordem.Length, "Finalização repetida.");
        for (int destino = 0; destino < 5; destino++)
        {
            Exigir(busca.Visitado[destino] == alcance[origem, destino], "Alcance divergente.");
            int[] caminho = Caminho(busca, destino);
            Exigir(caminho[0] == origem && caminho[^1] == destino && caminho.Distinct().Count() == caminho.Length, "Caminho inválido.");
            for (int p = 1; p < caminho.Length; p++)
            {
                Exigir(g[caminho[p - 1]].Contains(caminho[p]), "Aresta inexistente.");
                Exigir(Array.IndexOf(busca.Finalizacao, caminho[p]) < Array.IndexOf(busca.Finalizacao, caminho[p - 1]), "Filho deve finalizar antes do pai.");
            }
        }
    }
    // Ramificações: o retorno deve permitir explorar a próxima subárvore.
    var ramificado = Percorrer([[1, 2], [3], [4], [], []], 0);
    Exigir(ramificado.Ordem.SequenceEqual([0, 1, 3, 2, 4]), "Não aprofundou antes da próxima ramificação.");
    Exigir(ramificado.Finalizacao.SequenceEqual([3, 1, 4, 2, 0]), "Retorno incorreto entre subárvores.");
    var desconexo = Percorrer([[1], [0], []], 0);
    Exigir(desconexo.Ordem.SequenceEqual([0, 1]) && !desconexo.Visitado[2] && Caminho(desconexo, 2).Length == 0, "Inalcançável.");
    Exigir(Percorrer([[]], 0).Finalizacao.SequenceEqual([0]), "Vértice isolado.");
    Exigir(Percorrer([[0, 1, 1], [0]], 0).Ordem.SequenceEqual([0, 1]), "Laço ou duplicata.");
    Exigir(Percorrer([[1], []], 1).Ordem.SequenceEqual([1]), "Direção de arestas.");
    Exigir(Percorrer([[2, 1], [3], [3], []], 0).Ordem.SequenceEqual([0, 2, 3, 1]), "Ordem dos vizinhos.");
    Exigir(Caminho(r, 4).Length - 1 == 4 && g[0].Contains(2) && g[2].Contains(3) && g[3].Contains(4), "Contraexemplo ao caminho mínimo.");
    Rejeitar<ArgumentOutOfRangeException>(() => Percorrer([], 0));
    Rejeitar<ArgumentOutOfRangeException>(() => Percorrer(g, -1));
    Rejeitar<ArgumentOutOfRangeException>(() => Percorrer(g, 5));
    Rejeitar<ArgumentException>(() => Percorrer([[2]], 0));
    Rejeitar<ArgumentOutOfRangeException>(() => Caminho(r, 5));
}

sealed record Resultado(int Inicio, int[] Ordem, int[] Finalizacao, bool[] Visitado, int[] Pai);
