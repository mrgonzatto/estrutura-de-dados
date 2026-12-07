# 20 — Insertion Sort

Ordena `[5,1,4,2,3]` inserindo cada chave no prefixo já ordenado. Estados: `[1,5,4,2,3]`, `[1,4,5,2,3]`, `[1,2,4,5,3]` e `[1,2,3,4,5]`. Total: nove comparações entre valores, seis deslocamentos e quatro inserções.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/20-InsertionSort/InsertionSort.csproj
dotnet run --project exemplos/20-InsertionSort/InsertionSort.csproj -- --verificar
```

Na cópia independente: `dotnet run --project InsertionSort.csproj`.

## Funcionamento e contrato

Modifica o próprio array em ordem crescente (não decrescente). Guarda a chave antes de deslocar os valores maiores à direita, e depois escreve a chave na posição aberta. O prefixo processado permanece ordenado. Vazio e unitário exigem zero inserções; null é rejeitado.

As métricas contam somente comparações entre valores, deslocamentos de uma posição para a seguinte e escritas finais da chave. Recolocar uma chave que já estava na posição conta como inserção. Testes de limite e demais operações de CPU não entram nessa contagem. Não há trocas de pares nesta implementação.

O slide usa `while (j >= 0 && dados[j] > chave)`. O código completo expande a condição para contar as comparações sem avaliar o array quando j é negativo. A guarda de null, a instrumentação e as métricas não aparecem no trecho do slide. O núcleo é equivalente.

## Custos e estabilidade

Melhor caso O(n), pior O(n²), memória auxiliar do núcleo O(1). O número de deslocamentos coincide com o número de inversões estritas do array original; por isso, dados próximos da ordem tendem a precisar de menos deslocamentos. O histórico opcional de cópias por passagem pode usar O(n²) de memória e acrescenta tempo para cópias. Observadores recebem o array vivo e devem apenas ler.

Esta versão é estável porque só desloca valores estritamente maiores, sem inverter os iguais. Para `[2A,2B,1]`, a ordem final é `[1,2A,2B]`, comparando apenas os números. As etiquetas A e B representam identidades distintas com o mesmo valor 2.

## Validação

Compara com Array.Sort todos os 3.280 arrays de tamanhos 0 a 7 sobre {-1,0,1}. Confere prefixos, trecho ainda não processado, deslocamentos contra inversões, contagens e estabilidade por transporte das identidades nas posições reais de inserção. Verifica também o traço do carrossel, ordenado, inverso, vazio, unitário, extremos de int e null.
