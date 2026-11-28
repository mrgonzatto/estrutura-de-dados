// Estrutura de Dados (C#) — Introdução a grafos — @mr.gonzatto
// C# 12 / .NET 10 (material original: .NET 8). Grafo simples, não direcionado e sem pesos.
// Vértices: A, B, C, D, E. Arestas: AB, AC, BC, CD, DE.
// Cada aresta aparece nos conjuntos de seus dois extremos.
using System;
using System.Collections.Generic;
using System.Linq;

var grafo = new Dictionary<char, HashSet<char>>
{
    ['A'] = ['B', 'C'],
    ['B'] = ['A', 'C'],
    ['C'] = ['A', 'B', 'D'],
    ['D'] = ['C', 'E'],
    ['E'] = ['D']
};

if (grafo.TryGetValue('C', out var vizinhos))
{
    Console.WriteLine(string.Join(", ", vizinhos.Order()));
    Console.WriteLine($"Grau de C: {vizinhos.Count}");
}

bool ligados = grafo.TryGetValue('A', out var origem)
    && origem.Contains('E');
Console.WriteLine($"A e E têm ligação direta? {ligados}");

if (args.Contains("--verificar")) Verificacao.Executar(grafo);

static class Verificacao
{
    static void Conferir(bool condicao, string caso)
    {
        if (!condicao) throw new InvalidOperationException(caso);
    }

    public static void Executar(Dictionary<char, HashSet<char>> grafo)
    {
        Conferir(grafo.Count == 5, "Cinco vértices");
        Conferir(grafo.Sum(p => p.Value.Count) == 10, "Soma dos graus igual a 2E");
        Conferir(grafo['C'].SetEquals(new[] { 'A', 'B', 'D' }), "Vizinhos de C");
        Conferir(grafo['C'].Count == 3, "Grau de C");
        var arestas = new HashSet<string>();
        foreach (var (u, vizinhos) in grafo)
        {
            Conferir(!vizinhos.Contains(u), "Sem laços no exemplo simples");
            foreach (char v in vizinhos)
            {
                Conferir(grafo.TryGetValue(v, out var destino) && destino.Contains(u), "Simetria de aresta não direcionada");
                arestas.Add(u < v ? $"{u}{v}" : $"{v}{u}");
            }
        }
        Conferir(arestas.SetEquals(new[] { "AB", "AC", "BC", "CD", "DE" }), "Arestas exatas dos diagramas");
        Conferir(!grafo['A'].Contains('E'), "A e E não são adjacentes");
        Conferir(Caminho(grafo, "ACDE"), "Caminho A-C-D-E existe");
        Conferir(Caminho(grafo, "ABCA"), "Ciclo A-B-C-A existe");
        Conferir(!Caminho(grafo, "ADE"), "A-D não existe");
        Conferir(!grafo.TryGetValue('Z', out _), "Vértice ausente");
        Conferir(!new Dictionary<char, HashSet<char>>().TryGetValue('A', out _), "Grafo vazio");
        var isolado = new Dictionary<char, HashSet<char>> { ['X'] = [] };
        Conferir(isolado['X'].Count == 0, "Vértice isolado");
        var duplicatas = new HashSet<char> { 'B' };
        Conferir(!duplicatas.Add('B') && duplicatas.Count == 1, "HashSet não duplica vizinho");

        // Variante separada e direcionada: A -> B não implica B -> A.
        var dirigido = new Dictionary<char, HashSet<char>> { ['A'] = ['B'], ['B'] = [] };
        Conferir(dirigido['A'].Contains('B') && !dirigido['B'].Contains('A'), "Direção importa");

        // Variante ponderada: pesos são números fictícios, não distâncias reais.
        var pesos = new Dictionary<string, int> { ["AB"] = 4, ["AC"] = 2, ["BC"] = 1, ["CD"] = 3, ["DE"] = 2 };
        Conferir(pesos["AC"] + pesos["CD"] + pesos["DE"] == 7, "Custo A-C-D-E");
        Console.WriteLine("VERIFICAÇÃO OK: vértices, arestas, graus, simetria, caminhos, ciclo, vazio, isolado, duplicatas, direção e pesos.");
    }

    static bool Caminho(Dictionary<char, HashSet<char>> grafo, string vertices)
    {
        if (vertices.Length == 0) return false;
        for (int i = 0; i < vertices.Length; i++)
        {
            if (!grafo.ContainsKey(vertices[i])) return false;
            if (i + 1 < vertices.Length && !grafo[vertices[i]].Contains(vertices[i + 1])) return false;
        }
        return true;
    }
}
