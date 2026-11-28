#nullable enable
using System;
using System.Collections.Generic;

var bst = new Bst();
foreach (int valor in new[] { 50, 30, 70, 60, 80, 65 })
    bst.Inserir(valor);

Console.WriteLine(bst.Buscar(65)); // True
Console.WriteLine(bst.Buscar(62)); // False
Console.WriteLine(string.Join(", ", bst.EmOrdem()));

if (args.Contains("--verificar")) Validacao.Executar();

sealed class Bst
{
    private sealed class No(int valor)
    {
        public int Valor { get; } = valor;
        public No? Esquerda { get; set; }
        public No? Direita { get; set; }
    }

    private No? _raiz;

    public void Inserir(int valor) => _raiz = Inserir(_raiz, valor);

    private static No Inserir(No? no, int valor)
    {
        if (no is null) return new No(valor);

        if (valor < no.Valor)
            no.Esquerda = Inserir(no.Esquerda, valor);
        else if (valor > no.Valor)
            no.Direita = Inserir(no.Direita, valor);

        return no;
    }

    public bool Buscar(int valor)
    {
        No? no = _raiz;
        while (no is not null)
        {
            if (valor == no.Valor) return true;

            no = valor < no.Valor
                ? no.Esquerda
                : no.Direita;
        }
        return false;
    }

    public IEnumerable<int> EmOrdem() => EmOrdem(_raiz);

    private static IEnumerable<int> EmOrdem(No? no)
    {
        if (no is null) yield break;

        foreach (int v in EmOrdem(no.Esquerda))
            yield return v;

        yield return no.Valor;

        foreach (int v in EmOrdem(no.Direita))
            yield return v;
    }
}


static class Validacao
{
    public static void Executar()
    {
        var arvore = new Bst();
        if (arvore.Buscar(1) || arvore.EmOrdem().Any()) throw new Exception("Árvore vazia");
        foreach (int v in new[] { 50, 30, 70, 60, 80, 65, 50 }) arvore.Inserir(v);
        if (!arvore.EmOrdem().SequenceEqual(new[] { 30, 50, 60, 65, 70, 80 }) || !arvore.Buscar(65) || arvore.Buscar(62))
            throw new Exception("Inserção, duplicata e busca");
        Console.WriteLine("VERIFICAÇÃO OK");
    }
}
