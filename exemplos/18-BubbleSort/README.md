# 18 — Bubble Sort

Ordena o array `[5, 1, 4, 2, 3]` por trocas de vizinhos, reduzindo o limite a cada passagem. A primeira passagem produz `[1, 4, 2, 3, 5]`; a segunda, `[1, 2, 3, 4, 5]`. A terceira confirma que não há trocas e encerra. Total: nove comparações entre valores, seis trocas e três passagens.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/18-BubbleSort/BubbleSort.csproj
dotnet run --project exemplos/18-BubbleSort/BubbleSort.csproj -- --verificar
```

Na cópia independente: `dotnet run --project BubbleSort.csproj`.

## Funcionamento e contrato

O array é modificado no próprio lugar, em ordem crescente (não decrescente). Só há troca quando o valor à esquerda é estritamente maior. Valores iguais não são trocados entre si, preservando a estabilidade. A tupla de C# permite trocar os dois elementos sem escrever uma variável temporária explícita.

Depois de cada passagem, o maior valor do trecho ainda examinado ocupa sua posição final. O próximo limite pode ser reduzido. Se uma passagem inteira não fizer trocas, todo o array já está ordenado e a busca por novas trocas termina.

O array vazio e o unitário exigem zero passagens. Null é rejeitado. As métricas contam comparações entre valores (a condição `dados[i] <= dados[i + 1]`), trocas de pares e passagens; não contam todos os testes de laço e operações de CPU.

## Custos

Melhor caso O(n), com parada antecipada em dados já ordenados; pior caso O(n²). Memória auxiliar do núcleo O(1), pois ordena no próprio array. A demonstração registra cópias a cada passagem: esse histórico opcional pode consumir O(n²) de memória no pior caso e acrescentar tempo para as cópias. Os callbacks recebem o array vivo; observadores devem apenas ler, sem modificá-lo.

O Bubble Sort é útil para estudar comparações, trocas e invariantes. Em entradas grandes, seu custo quadrático o torna pouco eficiente.

Os trechos do carrossel omitem métricas, callbacks e a guarda de null, preservando o núcleo executado. As três passagens do exemplo incluem uma passagem final sem trocas.

## Validação

Compara com Array.Sort todos os 3.280 arrays de tamanhos 0 a 7 com valores em {-1,0,1}. Confere limites de comparações e passagens, igualdade entre número de trocas e inversões, e estabilidade por rastreio dos índices originais através dos eventos de troca. Também verifica os traços do carrossel, casos ordenado e inverso, vazio, unitário, extremos de int e null.
