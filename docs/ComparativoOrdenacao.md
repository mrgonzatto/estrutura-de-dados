# Comparativo das ordenações da série

As propriedades abaixo se referem às versões implementadas neste repositório, para arrays com acesso por índice O(1) e comparação O(1). O histórico opcional de cópias das demonstrações não faz parte da memória auxiliar do núcleo.

| Algoritmo | Episódio | Tempo no pior caso | Memória auxiliar do núcleo | Estável nesta versão? |
| --- | --- | --- | --- | --- |
| Bubble Sort | [18](../exemplos/18-BubbleSort/README.md) | O(n²) | O(1) | Sim |
| Selection Sort | [19](../exemplos/19-SelectionSort/README.md) | O(n²) | O(1) | Não |
| Insertion Sort | [20](../exemplos/20-InsertionSort/README.md) | O(n²) | O(1) | Sim |
| Merge Sort | [21](../exemplos/21-MergeSort/README.md) | O(n log n) | O(n), incluindo a pilha | Sim |
| Quick Sort | [22](../exemplos/22-QuickSort/README.md) | O(n²) | O(n) no pior caso, pela pilha | Não |
| Heap Sort | [23](../exemplos/23-HeapSort/README.md) | O(n log n) | O(1), iterativo | Não |

## Diferenças que a tabela não resume

- Bubble tem parada antecipada: em entrada já ordenada, melhor caso O(n).
- Selection ainda examina todo o trecho restante: n(n-1)/2 comparações, inclusive já ordenado.
- Insertion tem melhor caso O(n); deslocamentos coincidem com inversões estritas, aproveitando a ordem existente.
- Merge clássico não pula intervalos já ordenados; melhor e pior caso O(n log n). Reutiliza um único buffer O(n), além de pilha O(log n), já absorvida em O(n).
- Quick usa Lomuto e pivô final. Partições equilibradas têm O(n log n) de tempo e O(log n) de pilha. A média é O(n log n) para chaves distintas em ordem aleatória; ordenados, inversos e muitos iguais podem produzir o pior caso quadrático e pilha linear.
- Heap constrói o heap em O(n). A ordenação tem pior caso O(n log n) sem recursão; entradas todas iguais podem permitir descidas curtas, portanto não se atribui aqui o mesmo melhor caso a todos os dados.

Estabilidade significa preservar a ordem relativa dos elementos de mesmo valor. Um algoritmo não estável pode manter essa ordem em algumas entradas; ele não a garante em geral.

## Como escolher no contexto didático

Dados quase ordenados favorecem poucos deslocamentos do Insertion. Se estabilidade e pior caso O(n log n) forem requisitos, esta versão do Merge atende, com buffer O(n). Se o requisito for pior caso O(n log n) com memória auxiliar constante, o Heap iterativo atende. No Quick, examine pivô e distribuição das partições antes de atribuir custo à execução.

Essas observações não substituem medição na aplicação. A implementação, o tamanho da entrada, o custo do comparador e a distribuição dos dados influenciam o tempo real. As implementações da série são didáticas, não uma recomendação para substituir automaticamente bibliotecas de ordenação.

## Prática com os projetos

1. Compile a solução e execute a validação global.
2. Execute os seis exemplos com o mesmo array.
3. Repita com dados ordenados, inversos e repetidos.
4. Confira a definição de cada métrica. Trocas, deslocamentos e intercalações são operações distintas; não compare seus totais como se fossem a mesma unidade.
5. Ao medir tempo ou memória, desative o histórico de cópias e separe entrada/saída de console do núcleo do algoritmo.

```sh
dotnet build EstruturaDeDados.sln --configuration Release
dotnet run --project validacao/Validacao.csproj --configuration Release --no-build -- Release
```

A sequência planejada de ordenação está concluída. O catálogo contém 23 exemplos executáveis da série inteira. O comparativo é documentação, não um 24º aplicativo.

Repositório: https://github.com/mrgonzatto/estrutura-de-dados
