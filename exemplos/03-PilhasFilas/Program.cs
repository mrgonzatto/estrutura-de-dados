var pilha = new Stack<string>();
pilha.Push("Livro roxo"); pilha.Push("Livro turquesa"); pilha.Push("Livro laranja");
Console.WriteLine($"Pilha (LIFO): {pilha.Pop()}");
var fila = new Queue<string>();
fila.Enqueue("Ana"); fila.Enqueue("Bruno"); fila.Enqueue("Carla");
Console.WriteLine($"Fila (FIFO): {fila.Dequeue()}");
if (args.Contains("--verificar"))
{
    Exigir(pilha.Pop() == "Livro turquesa" && pilha.Pop() == "Livro roxo", "LIFO completo");
    Exigir(!pilha.TryPop(out _), "Pilha vazia");
    Exigir(fila.Dequeue() == "Bruno" && fila.Dequeue() == "Carla", "FIFO completo");
    Exigir(!fila.TryDequeue(out _), "Fila vazia");
    Console.WriteLine("VERIFICAÇÃO OK");
}

static void Exigir(bool condicao, string caso)
{
    if (!condicao) throw new InvalidOperationException(caso);
}
