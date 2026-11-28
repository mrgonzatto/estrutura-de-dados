foreach (var (caso, valores) in new (string, int[])[]
{
    ("LL",[30,20,10]),("RR",[10,20,30]),("LR",[30,10,20]),("RL",[10,30,20])
})
{
    var avl = new Avl();
    foreach (int valor in valores) avl.Inserir(valor);
    Console.WriteLine($"{caso}: raiz={avl.ValorRaiz}; em ordem={string.Join(", ", avl.EmOrdem())}");
    if (!avl.EstaValida()) throw new InvalidOperationException("AVL inválida");
}
if (args.Contains("--verificar"))
{
    var avl = new Avl();
    var referencia = new SortedSet<int>();
    var random = new Random(42);
    for (int i = 0; i < 1000; i++)
    {
        int valor = random.Next(-500, 501);
        avl.Inserir(valor);
        referencia.Add(valor);
        if (!avl.EstaValida() || !avl.EmOrdem().SequenceEqual(referencia)) throw new Exception("Invariante AVL");
    }
    if (referencia.Any(v => !avl.Buscar(v)) || avl.Buscar(10000)) throw new Exception("Busca AVL");
    if (!new Avl().EstaValida() || new Avl().Buscar(1)) throw new Exception("AVL vazia");
    Console.WriteLine("VERIFICAÇÃO OK");
}

sealed class Avl
{
    sealed class No(int valor)
    {
        public int Valor { get; } = valor;
        public int Altura { get; set; } = 1;
        public No? Esq { get; set; }
        public No? Dir { get; set; }
    }
    No? raiz;
    public int? ValorRaiz => raiz?.Valor;
    // Convenção da série: vazio tem altura 0 e folha tem altura 1.
    static int H(No? n) => n?.Altura ?? 0;
    static int FB(No n) => H(n.Esq) - H(n.Dir);
    static void Atualizar(No n) => n.Altura = 1 + Math.Max(H(n.Esq), H(n.Dir));
    static No Direita(No y)
    {
        No x = y.Esq!;
        No? meio = x.Dir;
        x.Dir = y;
        y.Esq = meio;
        // Atualizar primeiro o nó que desceu, depois o que subiu.
        Atualizar(y);
        Atualizar(x);
        return x;
    }
    static No Esquerda(No x)
    {
        No y = x.Dir!;
        No? meio = y.Esq;
        y.Esq = x;
        x.Dir = meio;
        Atualizar(x);
        Atualizar(y);
        return y;
    }
    public void Inserir(int valor) => raiz = Inserir(raiz, valor);
    static No Inserir(No? n, int valor)
    {
        if (n is null) return new No(valor);
        if (valor < n.Valor) n.Esq = Inserir(n.Esq, valor);
        else if (valor > n.Valor) n.Dir = Inserir(n.Dir, valor);
        else return n;
        // Reequilibrar na volta da recursão, preservando a ordem da BST.
        Atualizar(n);
        int fb = FB(n);
        if (fb > 1)
        {
            if (FB(n.Esq!) < 0) n.Esq = Esquerda(n.Esq!);
            return Direita(n);
        }
        if (fb < -1)
        {
            if (FB(n.Dir!) > 0) n.Dir = Direita(n.Dir!);
            return Esquerda(n);
        }
        return n;
    }
    public bool Buscar(int valor)
    {
        No? n = raiz;
        while (n is not null)
        {
            if (valor == n.Valor) return true;
            n = valor < n.Valor ? n.Esq : n.Dir;
        }
        return false;
    }
    public IEnumerable<int> EmOrdem() => EmOrdem(raiz);
    static IEnumerable<int> EmOrdem(No? n)
    {
        if (n is null) yield break;
        foreach (int v in EmOrdem(n.Esq)) yield return v;
        yield return n.Valor;
        foreach (int v in EmOrdem(n.Dir)) yield return v;
    }
    public bool EstaValida() => Validar(raiz, long.MinValue, long.MaxValue).Valida;
    static (bool Valida, int Altura) Validar(No? n, long minimo, long maximo)
    {
        if (n is null) return (true, 0);
        var e = Validar(n.Esq, minimo, n.Valor);
        var d = Validar(n.Dir, n.Valor, maximo);
        int altura = 1 + Math.Max(e.Altura, d.Altura);
        return (e.Valida && d.Valida && n.Valor > minimo && n.Valor < maximo
            && n.Altura == altura && Math.Abs(e.Altura - d.Altura) <= 1, altura);
    }
}
