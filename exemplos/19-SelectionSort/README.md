# 19 — Selection Sort

Ordena `[5, 1, 4, 2, 3]` por seleção do menor valor do trecho restante. Produz os estados `[1,5,4,2,3]`, `[1,2,4,5,3]`, `[1,2,3,5,4]` e `[1,2,3,4,5]`. Total: dez comparações entre valores, quatro trocas e quatro passagens.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/19-SelectionSort/SelectionSort.csproj
dotnet run --project exemplos/19-SelectionSort/SelectionSort.csproj -- --verificar
```

Na cópia independente da entrega: `dotnet run --project SelectionSort.csproj`.

## Contrato e funcionamento

Modifica o próprio array, ordenando em ordem crescente (não decrescente). Array vazio ou unitário exige zero passagens; null é rejeitado. A cada passagem, encontra o índice do menor valor do trecho restante e só depois faz, se necessário, uma troca com o início desse trecho. O prefixo concluído nunca precisa ser examinado de novo.

Esta versão evita trocas de uma posição com ela mesma. Usa n(n-1)/2 comparações entre valores e no máximo n-1 trocas, para n elementos. Melhor e pior caso O(n²), inclusive quando o array já está ordenado. O núcleo usa memória auxiliar O(1).

O registro opcional das cópias de cada passagem pode consumir O(n²) de memória e acrescenta o custo das cópias. Os callbacks recebem o array vivo e devem apenas observar, sem modificá-lo.

## Estabilidade

Esta implementação com troca direta não é estável. Em `[2A,2B,1]`, as etiquetas A e B representam identidades distintas com o mesmo valor 2. Ao trocar o primeiro 2 com o 1, obtém-se `[1,2B,2A]`, invertendo a ordem relativa dos iguais. O teste acompanha as identidades pelos eventos reais de troca do mesmo algoritmo; não usa uma implementação de ordenação diferente.

O núcleo mostrado no slide omite métricas, callbacks e a guarda de null. Usa `continue` quando não há troca; o programa completo usa um `if` equivalente para ainda registrar a passagem sem troca.

## Validação

Compara com Array.Sort todos os 3.280 arrays de tamanhos 0 a 7 sobre {-1,0,1}. Confere cada prefixo concluído com a referência, fórmula exata de comparações, limite de trocas e passagens. Também verifica os traços do carrossel, array ordenado e inverso, vazio, unitário, extremos de int, null e o contraexemplo de estabilidade.
