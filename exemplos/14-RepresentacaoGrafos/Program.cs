// Estrutura de Dados (C#) — Representação de grafos — @mr.gonzatto
// C# 12 / .NET 10. Mesmo grafo simples não direcionado do episódio anterior.
// A=0, B=1, C=2, D=3, E=4. Arestas: AB, AC, BC, CD, DE.
char[] vertices = ['A', 'B', 'C', 'D', 'E'];
List<int>[] lista =
[
    [1, 2],       // A: B, C
    [0, 2],       // B: A, C
    [0, 1, 3],    // C: A, B, D
    [2, 4],       // D: C, E
    [3]           // E: D
];

bool[,] matriz = new bool[5, 5];
for (int u = 0; u < lista.Length; u++)
    foreach (int v in lista[u])
        matriz[u, v] = true;

Console.WriteLine("Lista de adjacência:");
for (int u = 0; u < vertices.Length; u++)
    Console.WriteLine($"{vertices[u]}: {string.Join(", ", lista[u].Select(v => vertices[v]))}");
Console.WriteLine("Matriz de adjacência (1 = aresta; 0 = ausência):");
Console.WriteLine("  A B C D E");
for (int u = 0; u < vertices.Length; u++)
{
    var linha = Enumerable.Range(0, vertices.Length).Select(v => matriz[u, v] ? 1 : 0);
    Console.WriteLine($"{vertices[u]} {string.Join(" ", linha)}");
}

Console.WriteLine($"C na lista: {string.Join(", ", lista[2].Select(v => vertices[v]))}");
Console.WriteLine($"C na matriz: {string.Join(", ", Enumerable.Range(0, 5).Where(v => matriz[2, v]).Select(v => vertices[v]))}");
Console.WriteLine($"A-E na lista? {lista[0].Contains(4)}");
Console.WriteLine($"A-E na matriz? {matriz[0, 4]}");
Console.WriteLine($"Entradas das listas: {lista.Sum(vizinhos => vizinhos.Count)}");
Console.WriteLine($"Células da matriz: {matriz.Length}");

if (args.Contains("--verificar")) Verificacao.Executar(lista, matriz);

static class Verificacao
{
    static void Exigir(bool condicao, string caso)
    {
        if (!condicao) throw new InvalidOperationException(caso);
    }

    public static void Executar(List<int>[] lista, bool[,] matriz)
    {
        int[,] esperada =
        {
            {0,1,1,0,0},
            {1,0,1,0,0},
            {1,1,0,1,0},
            {0,0,1,0,1},
            {0,0,0,1,0}
        };
        Exigir(lista.Length == 5 && matriz.GetLength(0) == 5 && matriz.GetLength(1) == 5, "Dimensões");
        int uns = 0;
        for (int u = 0; u < 5; u++)
        {
            Exigir(lista[u].Distinct().Count() == lista[u].Count, "Sem vizinhos repetidos");
            for (int v = 0; v < 5; v++)
            {
                Exigir(matriz[u, v] == (esperada[u, v] == 1), "25 células canônicas");
                Exigir(matriz[u, v] == lista[u].Contains(v), "Equivalência lista/matriz");
                Exigir(matriz[u, v] == matriz[v, u], "Simetria");
                if (matriz[u, v]) uns++;
            }
            Exigir(!matriz[u, u], "Diagonal sem laços");
        }
        Exigir(uns == 10 && lista.Sum(l => l.Count) == 10 && matriz.Length == 25, "2E = 10 e V² = 25");
        Exigir(lista[2].SequenceEqual(new[] {0, 1, 3}), "Vizinhos de C");
        Exigir(!lista[0].Contains(4) && !matriz[0, 4] && !matriz[2, 4], "Arestas AE e CE ausentes");

        // A conversão inversa deve recuperar todas as listas do exemplo.
        for (int u = 0; u < 5; u++)
        {
            int linha = u;
            var recuperada = Enumerable.Range(0, 5).Where(v => matriz[linha, v]);
            Exigir(recuperada.SequenceEqual(lista[u]), "Conversão inversa");
        }

        var vazio = new bool[0, 0];
        Exigir(vazio.Length == 0, "Grafo vazio");
        var isolado = new bool[1, 1];
        Exigir(!isolado[0, 0], "Vértice isolado");
        var dirigido = new bool[2, 2];
        dirigido[0, 1] = true;
        Exigir(!dirigido[1, 0], "Matriz direcionada não precisa ser simétrica");
        bool lancou = false;
        try { _ = matriz[5, 0]; } catch (IndexOutOfRangeException) { lancou = true; }
        Exigir(lancou, "Índice ausente precisa ser tratado antes do acesso");
        Console.WriteLine("VERIFICAÇÃO OK: 25 células, equivalência, simetria, graus, arestas, conversão inversa, vazio, isolado, direção e limites.");
    }
}
