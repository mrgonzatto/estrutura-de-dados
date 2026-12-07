using System.Text;

Console.OutputEncoding = new UTF8Encoding(false);
if (args.Contains("--verificar"))
{
    Verificar();
    Console.WriteLine("VERIFICAÇÃO OK — Insertion Sort.");
    return;
}
int[] dados = [5, 1, 4, 2, 3];
Console.WriteLine("Insertion Sort: inserção no prefixo ordenado");
Console.WriteLine("Inicial: " + string.Join(", ", dados));
List<(int Passagem, int[] Valores)> registros = [];
var resultado = InsertionSort(dados, (passagem, valores, _) => registros.Add((passagem, valores.ToArray())));
foreach (var registro in registros)
    Console.WriteLine($"Após a passagem {registro.Passagem}: " + string.Join(", ", registro.Valores));
Console.WriteLine("Comparações entre valores: " + resultado.Comparacoes);
Console.WriteLine("Deslocamentos: " + resultado.Deslocamentos);
Console.WriteLine("Inserções: " + resultado.Insercoes);
var ordenado = InsertionSort([1, 2, 3, 4, 5]);
Console.WriteLine($"Já ordenado: {ordenado.Comparacoes} comparações; {ordenado.Deslocamentos} deslocamentos; {ordenado.Insercoes} inserções.");
Console.WriteLine("Esta versão é estável: iguais não são deslocados entre si.");

// O observador recebe passagem, array vivo e posição de inserção; deve apenas ler.
static Estatisticas InsertionSort(int[] dados, Action<int, int[], int>? aoConcluirPassagem = null)
{
    ArgumentNullException.ThrowIfNull(dados);
    long comparacoes = 0;
    long deslocamentos = 0;
    int insercoes = 0;
    for (int i = 1; i < dados.Length; i++)
    {
        int chave = dados[i];
        int j = i - 1;
        // Forma expandida do while do slide para contar somente comparações de valores.
        while (j >= 0)
        {
            comparacoes++;
            if (dados[j] <= chave) break;
            dados[j + 1] = dados[j];
            deslocamentos++;
            j--;
        }
        dados[j + 1] = chave;
        insercoes++;
        aoConcluirPassagem?.Invoke(i, dados, j + 1);
    }
    return new Estatisticas(comparacoes, deslocamentos, insercoes);
}

static void Verificar()
{
    static void Exigir(bool condicao, string mensagem)
    {
        if (!condicao) throw new InvalidOperationException(mensagem);
    }
    int[] exemplo = [5, 1, 4, 2, 3];
    List<int[]> passagens = [];
    var r = InsertionSort(exemplo, (_, valores, _) => passagens.Add(valores.ToArray()));
    int[][] esperado = [[1, 5, 4, 2, 3], [1, 4, 5, 2, 3], [1, 2, 4, 5, 3], [1, 2, 3, 4, 5]];
    Exigir(r == new Estatisticas(9, 6, 4) && passagens.Count == 4, "Contagens do carrossel.");
    for (int p = 0; p < 4; p++) Exigir(passagens[p].SequenceEqual(esperado[p]), "Passagem divergente do carrossel.");
    Exigir(InsertionSort([1, 2, 3, 4, 5]) == new Estatisticas(4, 0, 4), "Melhor caso.");
    Exigir(InsertionSort([5, 4, 3, 2, 1]) == new Estatisticas(10, 10, 4), "Caso inverso.");
    Exigir(InsertionSort([]) == new Estatisticas(0, 0, 0), "Vazio.");
    Exigir(InsertionSort([7]) == new Estatisticas(0, 0, 0), "Unitário.");
    int[] extremos = [int.MaxValue, 0, int.MinValue, int.MaxValue];
    InsertionSort(extremos);
    Exigir(extremos.SequenceEqual([int.MinValue, 0, int.MaxValue, int.MaxValue]), "Extremos de int.");
    // Identidades são transportadas pelas posições de inserção observadas no algoritmo real.
    static void Transportar(int[] ids, int origem, int destino)
    {
        int identidadeChave = ids[origem];
        Array.Copy(ids, destino, ids, destino + 1, origem - destino);
        ids[destino] = identidadeChave;
    }
    int[] iguais = [2, 2, 1];
    int[] identidades = [0, 1, 2];
    InsertionSort(iguais, (i, _, destino) => Transportar(identidades, i, destino));
    Exigir(iguais.SequenceEqual([1, 2, 2]) && identidades.SequenceEqual([2, 0, 1]), "Estabilidade do exemplo 2A,2B,1.");
    // Todos os 3.280 arrays de tamanhos 0..7 sobre {-1,0,1}.
    for (int tamanho = 0; tamanho <= 7; tamanho++)
    {
        int quantidade = (int)Math.Pow(3, tamanho);
        for (int caso = 0; caso < quantidade; caso++)
        {
            int[] dados = new int[tamanho];
            int valor = caso;
            for (int i = 0; i < tamanho; i++) { dados[i] = valor % 3 - 1; valor /= 3; }
            int[] original = dados.ToArray();
            int[] referencia = dados.ToArray();
            Array.Sort(referencia);
            int[] ids = Enumerable.Range(0, tamanho).ToArray();
            long inversoes = 0;
            for (int i = 0; i < tamanho; i++)
                for (int j = i + 1; j < tamanho; j++) if (original[i] > original[j]) inversoes++;
            int chamadas = 0;
            var resultado = InsertionSort(dados, (i, atual, destino) =>
            {
                chamadas++;
                Exigir(destino >= 0 && destino <= i, "Destino fora do prefixo.");
                Transportar(ids, i, destino);
                // Referência: ordenar apenas o prefixo original já processado.
                Exigir(atual.Take(i + 1).SequenceEqual(original.Take(i + 1).Order()), "Prefixo incorreto.");
                Exigir(atual.Skip(i + 1).SequenceEqual(original.Skip(i + 1)), "Trecho não processado foi alterado.");
            });
            Exigir(dados.SequenceEqual(referencia), "Divergência com Array.Sort.");
            Exigir(resultado.Deslocamentos == inversoes, "Deslocamentos devem coincidir com inversões.");
            Exigir(resultado.Comparacoes <= (long)tamanho * (tamanho - 1) / 2, "Comparações excessivas.");
            Exigir(resultado.Insercoes == Math.Max(0, tamanho - 1) && chamadas == resultado.Insercoes, "Inserções incorretas.");
            if (inversoes == 0) Exigir(resultado.Comparacoes == Math.Max(0, tamanho - 1), "Melhor caso incorreto.");
            for (int i = 0; i < tamanho; i++)
            {
                Exigir(dados[i] == original[ids[i]], "Identidade divergiu do valor.");
                if (i > 0 && dados[i - 1] == dados[i]) Exigir(ids[i - 1] < ids[i], "Ordem de iguais não foi preservada.");
            }
        }
    }
    try { InsertionSort(null!); }
    catch (ArgumentNullException) { return; }
    throw new InvalidOperationException("Array nulo deveria ser rejeitado.");
}

sealed record Estatisticas(long Comparacoes, long Deslocamentos, int Insercoes);
