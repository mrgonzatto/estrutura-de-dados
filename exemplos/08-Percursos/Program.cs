#nullable enable

using System;
using System.Collections.Generic;

var raiz = new No("A",
    new No("B", new No("D"), new No("E")),
    new No("C", direita: new No("F")));

Mostrar("Pré-ordem", PreOrdem);
Mostrar("Em ordem", EmOrdem);
Mostrar("Pós-ordem", PosOrdem);
Mostrar("Por níveis", PorNiveis);

if (args.Contains("--verificar"))
{
    var casos = new (Action<No?, List<string>> Percorrer, string Esperado)[]
    {
        (PreOrdem,"A,B,D,E,C,F"),(EmOrdem,"D,B,E,A,C,F"),
        (PosOrdem,"D,E,B,F,C,A"),(PorNiveis,"A,B,C,D,E,F")
    };
    foreach (var (percorrer, esperado) in casos)
    {
        var visitas = new List<string>();
        percorrer(raiz, visitas);
        if (string.Join(",", visitas) != esperado) throw new InvalidOperationException("Percurso");
        visitas.Clear(); percorrer(null, visitas);
        if (visitas.Count != 0) throw new InvalidOperationException("Árvore vazia");
    }
    Console.WriteLine("VERIFICAÇÃO OK");
}

void Mostrar(string titulo, Action<No?, List<string>> percorrer)
{
    var visitas = new List<string>();
    percorrer(raiz, visitas);
    Console.WriteLine($"{titulo}: {string.Join(" → ", visitas)}");
}

static void PreOrdem(No? no, List<string> visitas)
{
    if (no is null) return;
    visitas.Add(no.Valor);
    PreOrdem(no.Esquerda, visitas);
    PreOrdem(no.Direita, visitas);
}

static void EmOrdem(No? no, List<string> visitas)
{
    if (no is null) return;
    EmOrdem(no.Esquerda, visitas);
    visitas.Add(no.Valor);
    EmOrdem(no.Direita, visitas);
}

static void PosOrdem(No? no, List<string> visitas)
{
    if (no is null) return;
    PosOrdem(no.Esquerda, visitas);
    PosOrdem(no.Direita, visitas);
    visitas.Add(no.Valor);
}

static void PorNiveis(No? raiz, List<string> visitas)
{
    if (raiz is null) return;
    var fila = new Queue<No>();
    fila.Enqueue(raiz);

    while (fila.Count > 0)
    {
        var no = fila.Dequeue();
        visitas.Add(no.Valor);
        if (no.Esquerda is No esquerda) fila.Enqueue(esquerda);
        if (no.Direita is No direita) fila.Enqueue(direita);
    }
}

sealed class No
{
    public string Valor { get; }
    public No? Esquerda { get; }
    public No? Direita { get; }

    public No(string valor, No? esquerda = null, No? direita = null)
    {
        Valor = valor;
        Esquerda = esquerda;
        Direita = direita;
    }
}
