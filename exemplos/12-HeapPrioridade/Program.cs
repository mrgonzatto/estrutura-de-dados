// Estrutura de Dados (C#) — Heap e fila de prioridade
// @mr.gonzatto — C# 12 / .NET 10 (material original: .NET 8)
// Execute com --verificar para conferir também os casos de borda e os diagramas.
using System;
using System.Collections.Generic;
using System.Linq;

var fila = new PriorityQueue<string, int>();
fila.Enqueue("Corrigir falha", 1);
fila.Enqueue("Responder e-mail", 3);
fila.Enqueue("Revisar código", 2);
fila.Enqueue("Organizar arquivos", 7);
fila.Enqueue("Atualizar docs", 5);
fila.Enqueue("Executar testes", 4);

// TryPeek consulta sem remover. Em fila vazia retorna false.
if (fila.TryPeek(out var proxima, out var prioridade))
    Console.WriteLine($"Próxima: {proxima} (p={prioridade})");

// TryDequeue remove em ordem de prioridade; não lança por estar vazia.
while (fila.TryDequeue(out var tarefa, out var p))
    Console.WriteLine($"{p}: {tarefa}");

if (args.Contains("--verificar"))
    Verificacao.Executar();

static class Verificacao
{
    static void Conferir(bool condicao, string cenario)
    {
        if (!condicao) throw new InvalidOperationException(cenario);
    }

    public static void Executar()
    {
        var q = new PriorityQueue<string, int>();
        string[] nomes = ["Corrigir falha", "Responder e-mail", "Revisar código", "Organizar arquivos", "Atualizar docs", "Executar testes"];
        int[] prioridades = [1, 3, 2, 7, 5, 4];
        for (int i = 0; i < nomes.Length; i++) q.Enqueue(nomes[i], prioridades[i]);
        Conferir(q.TryPeek(out var primeiro, out var p) && primeiro == nomes[0] && p == 1 && q.Count == 6, "Consulta sem remoção");
        var saida = new List<int>();
        var tarefas = new List<string>();
        while (q.TryDequeue(out var tarefa, out var prioridade))
        {
            saida.Add(prioridade);
            tarefas.Add(tarefa);
        }
        Conferir(saida.SequenceEqual(new[] { 1, 2, 3, 4, 5, 7 }), "Ordem das prioridades");
        Conferir(tarefas.SequenceEqual(new[] { nomes[0], nomes[2], nomes[1], nomes[5], nomes[4], nomes[3] }), "Associação tarefa/prioridade");
        Conferir(!q.TryPeek(out _, out _) && !q.TryDequeue(out _, out _), "Fila vazia");
        bool lancou = false;
        try { q.Dequeue(); } catch (InvalidOperationException) { lancou = true; }
        Conferir(lancou, "Dequeue lança em fila vazia");

        // Prioridades e elementos repetidos são aceitos. Não se presume FIFO em empate.
        q.Enqueue("A", 2); q.Enqueue("B", 2); q.Enqueue("A", 2);
        var empates = new List<string>();
        while (q.TryDequeue(out var item, out p))
        {
            Conferir(p == 2, "Prioridade repetida");
            empates.Add(item);
        }
        Conferir(empates.Count == 3 && empates.Count(x => x == "A") == 2 && empates.Count(x => x == "B") == 1, "Duplicatas preservadas");
        q.Enqueue("Negativa", -1); q.Enqueue("Zero", 0);
        Conferir(q.Dequeue() == "Negativa", "Menor inteiro inclusive negativo");

        var max = new PriorityQueue<string, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));
        max.Enqueue("Baixa", 1); max.Enqueue("Alta", 7);
        Conferir(max.Dequeue() == "Alta", "Comparador invertido: maior primeiro");

        // Simulação do heap BINÁRIO didático. PriorityQueue do .NET usa heap quaternário.
        var heap = new List<int>(prioridades);
        Conferir(EhMinHeap(heap), "Heap inicial dos diagramas");
        heap.Add(0);
        int indice = heap.Count - 1;
        var estados = new List<string> { string.Join(",", heap) };
        while (indice > 0)
        {
            int pai = (indice - 1) / 2;
            if (heap[pai] <= heap[indice]) break;
            (heap[pai], heap[indice]) = (heap[indice], heap[pai]);
            indice = pai;
            estados.Add(string.Join(",", heap));
        }
        Conferir(estados.SequenceEqual(new[] { "1,3,2,7,5,4,0", "1,3,0,7,5,4,2", "0,3,1,7,5,4,2" }), "Inserção 0: estados exatos");
        Conferir(EhMinHeap(heap), "Heap após subir 0");

        heap = new List<int>(prioridades); // Reiniciar, independente da inserção anterior.
        heap[0] = heap[^1]; heap.RemoveAt(heap.Count - 1);
        Conferir(heap.SequenceEqual(new[] { 4, 3, 2, 7, 5 }), "Remoção 1: último assume raiz");
        (heap[0], heap[2]) = (heap[2], heap[0]);
        Conferir(heap.SequenceEqual(new[] { 2, 3, 4, 7, 5 }) && EhMinHeap(heap), "Remoção 1: trocar com menor filho");
        Conferir(prioridades.Where(x => x != 1 && x != 2).Min() == 3, "Desafio: terceira retirada");
        Console.WriteLine("VERIFICAÇÃO OK: saídas, fila vazia, duplicatas, empates, negativos, max-heap e estados dos diagramas.");
    }

    static bool EhMinHeap(IReadOnlyList<int> heap)
    {
        for (int i = 1; i < heap.Count; i++)
            if (heap[(i - 1) / 2] > heap[i]) return false;
        return true;
    }
}
