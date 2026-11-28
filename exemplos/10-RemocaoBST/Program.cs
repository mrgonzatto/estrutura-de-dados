#nullable enable
using System;
using System.Collections.Generic;

var bst = new Bst();
foreach (int valor in new[] { 50, 30, 70, 60, 80, 65 })
    bst.Inserir(valor);

Console.WriteLine(string.Join(", ", bst.EmOrdem()));
foreach (int valor in new[] { 30, 60, 70 })
{
    bst.Remover(valor);
    Console.WriteLine(string.Join(", ", bst.EmOrdem()));
}

if (args.Contains("--verificar")) Validacao.Executar();

sealed class Bst
{
    private sealed class No(int valor)
    {
        public int Valor { get; set; } = valor;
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

    public void Remover(int valor) => _raiz = Remover(_raiz, valor);

    private static No? Remover(No? no, int valor)
    {
        if (no is null) return null;

        if (valor < no.Valor)
            no.Esquerda = Remover(no.Esquerda, valor);
        else if (valor > no.Valor)
            no.Direita = Remover(no.Direita, valor);
        else
            return RemoverNo(no);

        return no;
    }

    private static No? RemoverNo(No no)
    {
        if (no.Esquerda is null) return no.Direita;
        if (no.Direita is null) return no.Esquerda;

        No sucessor = Menor(no.Direita);
        no.Valor = sucessor.Valor;
        no.Direita = Remover(no.Direita, sucessor.Valor);
        return no;
    }

    private static No Menor(No no)
    {
        while (no.Esquerda is No esquerda)
            no = esquerda;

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
        arvore.Remover(1);
        if (arvore.EmOrdem().Any()) throw new Exception("Remoção em vazio");
        foreach (int v in new[] { 50, 30, 70, 60, 80, 65 }) arvore.Inserir(v);
        arvore.Remover(50);
        if (!arvore.EmOrdem().SequenceEqual(new[] { 30, 60, 65, 70, 80 })) throw new Exception("Sucessor e promoção de 65");
        var referencia = new SortedSet<int>();
        arvore = new Bst();
        var random = new Random(42);
        for (int i = 0; i < 500; i++)
        {
            int valor = random.Next(-50, 51);
            if (random.Next(2) == 0) { arvore.Inserir(valor); referencia.Add(valor); }
            else { arvore.Remover(valor); referencia.Remove(valor); }
            if (!arvore.EmOrdem().SequenceEqual(referencia)) throw new Exception("Regressão inserir/remover");
        }
        foreach (int v in referencia.ToArray()) arvore.Remover(v);
        if (arvore.EmOrdem().Any()) throw new Exception("Esvaziar árvore");
        Console.WriteLine("VERIFICAÇÃO OK");
    }
}
