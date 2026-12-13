# 22 — Quick Sort

Usa Lomuto com último elemento como pivô. No array `[5,1,4,2,3]`, a primeira partição posiciona o 3 no índice 2, produzindo `[1,2,3,5,4]`. Depois particiona `[1,2]` com pivô 2 e `[5,4]` com pivô 4. Total: seis comparações entre valores, quatro trocas efetivas e três partições.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/22-QuickSort/QuickSort.csproj
dotnet run --project exemplos/22-QuickSort/QuickSort.csproj -- --verificar
```

Na cópia independente: `dotnet run --project QuickSort.csproj`.

## Funcionamento e contrato

QuickSort<T> recebe array, IComparer<T> opcional e observador opcional. Usa Comparer<T>.Default quando não é informado outro comparador; os elementos precisam ser comparáveis por ele. Para int, ordena crescentemente. Modifica o array original, sem outro array para particionar. Null é rejeitado; vazio e unitário não exigem partições.

Os intervalos são inclusivos `[inicio,fim]`. O pivô é `dados[fim]`. O índice limite marca a próxima posição dos elementos menores ou iguais ao pivô. Após a varredura, troca o pivô com limite: à esquerda ficam valores <= pivô e à direita valores > pivô. O pivô já está em uma posição final; recursões excluem seu índice.

Trocar evita operações de uma posição com ela mesma. As métricas contam chamadas ao comparador entre valores, trocas de índices distintos e partições de intervalos com pelo menos dois elementos. Não contam todos os testes de laço ou operações de CPU.

## Custos, limites e estabilidade

Partições equilibradas produzem O(n log n); pior caso O(n²). Em média, para chaves distintas em ordem aleatória, o tempo é O(n log n). Esta versão tem pivô final determinístico: dados ordenados, inversos ou muitos iguais podem gerar partições degeneradas. Cinco valores ordenados ou iguais exigem dez comparações.

A partição usa memória auxiliar O(1), mas a recursão usa O(log n) quando equilibrada e O(n) no pior caso. Portanto, esta implementação completa não tem memória auxiliar total O(1). Entradas grandes com partições degeneradas podem esgotar a pilha de chamadas. Escolha de pivô mais cuidadosa, partição em três vias e recursão só no lado menor são melhorias fora do escopo desta versão didática.

Não é estável: `[2A,2B,1]` pode se tornar `[1,2B,2A]`. As etiquetas são identidades distintas com o mesmo valor 2. O mesmo algoritmo genérico reproduz esse contraexemplo nos testes.

Observadores recebem o array vivo e devem apenas ler. A demonstração copia o array completo a cada partição, podendo usar O(n²) de memória e tempo adicionais no histórico. Os slides omitem métricas e observadores; Trocar é inicializado como função local e ignora índices iguais.

## Validação

Todos os 3.280 arrays de tamanhos 0 a 7 sobre {-1,0,1}, comparados com Array.Sort. Repete os casos com objetos identificados, conferindo ordenação, preservação das identidades e métricas. Verifica as relações de cada lado do pivô, posição final do pivô, traço do exemplo, ordenado, inverso, iguais, extremos de int, comprimentos maiores até 128, vazio, unitário, null e o contraexemplo de estabilidade.
