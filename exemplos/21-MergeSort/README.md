# 21 — Merge Sort

Ordena `[5,1,4,2,3]` dividindo o intervalo em duas metades e intercalando as partes já ordenadas. A divisão usa fim exclusivo: `[inicio,fim)`. O primeiro corte gera `[5,1]` e `[4,2,3]`.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/21-MergeSort/MergeSort.csproj
dotnet run --project exemplos/21-MergeSort/MergeSort.csproj -- --verificar
```

Na cópia independente: `dotnet run --project MergeSort.csproj`.

## Funcionamento e contrato

O método genérico MergeSort<T> recebe um array, um IComparer<T> opcional e um observador opcional. Sem comparador explícito, usa Comparer<T>.Default; os elementos precisam ser comparáveis por ele. Para int, a comparação é numérica crescente. O array original recebe o resultado final. Null é rejeitado; vazio e unitário não exigem intercalações.

Aloca uma única área auxiliar de tamanho n e a reutiliza nas intercalações. Cada metade é ordenada antes de intercalar. Os índices i e j acompanham as frentes; k escreve o resultado no auxiliar. Ao esgotar uma metade, o restante da outra é copiado. Depois, o intervalo é copiado de volta ao array original.

No exemplo, as intercalações são `[1,5]`, `[2,3]`, `[2,3,4]` e `[1,2,3,4,5]`. Total: oito comparações de valores e quatro intercalações. A última intercalação compara 1 com 2, e depois 5 com 2, 3 e 4. O restante 5 é copiado sem nova comparação de valores.

## Custos e estabilidade

Esta versão clássica, sem atalho para intervalos já ordenados, tem tempo O(n log n) no melhor e pior caso. O array auxiliar usa O(n), e a pilha recursiva O(log n); o total auxiliar é O(n). A saída é escrita no array original, mas o algoritmo não tem memória auxiliar O(1).

Em empate, `comparador.Compare(...) <= 0` escolhe a metade esquerda, preservando a estabilidade. O exemplo `[2A,2B,1]` termina `[1,2A,2B]`. O teste usa o mesmo algoritmo genérico com objetos identificados, comparando apenas o valor.

As contagens incluem apenas chamadas ao comparador entre frentes; não incluem testes de limite, cópias ou todas as operações de CPU. O observador recebe o array vivo e deve apenas ler. A demonstração guarda cópias dos intervalos: esse histórico adicional pode ocupar O(n log n) de memória. Os trechos dos slides omitem apenas instrumentação e métricas; funções locais, comparador e auxiliar são inicializados pelo método completo.

## Validação

Todos os 3.280 arrays de tamanhos 0 a 7 sobre {-1,0,1}, comparados com Array.Sort. Repete os 3.280 casos com objetos identificados para conferir estabilidade. Verifica cada intervalo intercalado, limite de comparações, número de intercalações, traço exato do exemplo, ordenado, inverso, extremos de int, comprimentos ímpares e maiores, vazio, unitário e null.
