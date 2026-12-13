# 23 — Heap Sort

Retoma o heap máximo do episódio 12 para ordenar `[5,1,4,2,3]`. Constrói `[5,3,4,2,1]`; depois extrai o maior para o fim do heap ativo e restaura a raiz. Total: nove comparações entre valores, oito trocas efetivas e quatro extrações.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/23-HeapSort/HeapSort.csproj
dotnet run --project exemplos/23-HeapSort/HeapSort.csproj -- --verificar
```

Na cópia independente: `dotnet run --project HeapSort.csproj`.

## Contrato e funcionamento

HeapSort<T> modifica o array original, usando IComparer<T> opcional ou Comparer<T>.Default. Elementos devem ser comparáveis pelo comparador escolhido. Para int, ordena crescentemente. Null é rejeitado; vazio e unitário não fazem extrações.

Começa no último nó com filhos, índice n/2-1, construindo o heap de baixo para cima. Em Descer, escolhe o maior filho e o compara com o pai. Se necessário, troca e continua iterativamente. Calcula filhos apenas quando raiz < tamanho/2, evitando calcular 2*raiz+1 para índices que poderiam transbordar.

Na extração, troca índice 0 com o último do heap ativo. O tamanho ativo diminui, o máximo extraído permanece no sufixo e o restante volta a ser heap máximo. O tamanho é exclusivo: índices válidos são 0 até tamanho-1.

## Custos e estabilidade

Construção bottom-up O(n); ordenação total O(n log n) no pior caso. O núcleo é inteiramente iterativo e usa memória auxiliar O(1), sem pilha recursiva nem array auxiliar. Não se afirma melhor caso O(n log n) para todos os dados: com valores todos iguais, as descidas podem terminar imediatamente.

Esta versão não é estável: [2A,2B,1] pode terminar [1,2B,2A]. O teste usa objetos identificados no mesmo algoritmo, comparando apenas o valor.

Contamos chamadas ao comparador entre valores, trocas de índices distintos e extrações; não todas as operações de CPU. O observador recebe o array vivo e deve apenas ler. A demonstração copia o array completo a cada etapa, podendo usar O(n²) adicional para o histórico. O slide de Descer usa condição combinada equivalente à expansão que conta comparações no programa completo.

## Validação

Todos os 3.280 arrays de tamanhos 0 a 7 sobre {-1,0,1}, comparados com Array.Sort. Repete com objetos identificados. A cada etapa confere heap ativo, sufixo ordenado e relação entre eles. Verifica o traço do carrossel, métricas, contraexemplo de estabilidade, vazio, unitário, null, extremos de int, ordenado, inverso, iguais e casos maiores até 128.
