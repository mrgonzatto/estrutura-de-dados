int[] numeros = [10, 20, 30];
Console.WriteLine($"Vetor: {string.Join(", ", numeros)}");
Console.WriteLine($"Índice 1: {numeros[1]}");
int[,] matriz = { { 1, 2, 3 }, { 4, 5, 6 } };
Console.WriteLine($"Matriz: {matriz.GetLength(0)} x {matriz.GetLength(1)}");
Console.WriteLine($"Posição [1,2]: {matriz[1, 2]}");
if (args.Contains("--verificar"))
{
    Exigir(numeros.Length == 3 && numeros[0] == 10 && numeros[^1] == 30, "Limites do vetor");
    Exigir(Array.Empty<int>().Length == 0, "Vetor vazio");
    bool lancou = false;
    try { _ = numeros[3]; } catch (IndexOutOfRangeException) { lancou = true; }
    Exigir(lancou && matriz[1, 2] == 6 && matriz.Length == 6, "Índice inválido e dimensões");
    Console.WriteLine("VERIFICAÇÃO OK");
}

static void Exigir(bool condicao, string caso)
{
    if (!condicao) throw new InvalidOperationException(caso);
}
