# Estrutura de Dados em C#

Exemplos da série **Estrutura de Dados (C#)**, de Maurício Gonzatto — **@mr.gonzatto**.

Código para acompanhar as explicações visuais, executar as operações e conferir os resultados. Cada tema é um aplicativo de console independente: abra a solução inteira ou execute somente o exemplo que está estudando.

## Pré-requisitos

- [.NET SDK 10 ou superior estável](https://dotnet.microsoft.com/download).
- Terminal e editor de sua preferência. A solução é `EstruturaDeDados.sln`.

O alvo é **.NET 10 LTS** e a sintaxe é **C# 12**, preservando o estilo dos exemplos da série. O `global.json` permite um SDK estável mais novo; o runtime .NET 10 continua necessário para executar o alvo. Para um ambiente novo, instalar o SDK 10 atende aos dois requisitos.

## Comece aqui

Na pasta do repositório:

```sh
dotnet build EstruturaDeDados.sln
dotnet run --project exemplos/01-ArraysMatrizes/ArraysMatrizes.csproj
dotnet run --project exemplos/13-Grafos/Grafos.csproj
```

Para abrir no Visual Studio, selecione um projeto de exemplo como projeto de inicialização.

## Tópicos em ordem

| Episódio | Exemplo |
| --- | --- |
| 01 | [Arrays e matrizes](exemplos/01-ArraysMatrizes/README.md) |
| 02 | [List<T> e LinkedList<T>](exemplos/02-Listas/README.md) |
| 03 | [Pilhas e filas](exemplos/03-PilhasFilas/README.md) |
| 04 | [Dicionários](exemplos/04-Dicionarios/README.md) |
| 05 | [Conjuntos](exemplos/05-Conjuntos/README.md) |
| 06 | [Coleções ordenadas](exemplos/06-ColecoesOrdenadas/README.md) |
| 07 | [Introdução a árvores](exemplos/07-Arvores/README.md) |
| 08 | [Árvores binárias e percursos](exemplos/08-Percursos/README.md) |
| 09 | [Árvore binária de busca](exemplos/09-BST/README.md) |
| 10 | [Remoção em BST](exemplos/10-RemocaoBST/README.md) |
| 11 | [Árvores AVL](exemplos/11-AVL/README.md) |
| 12 | [Heap e fila de prioridade](exemplos/12-HeapPrioridade/README.md) |
| 13 | [Introdução a grafos](exemplos/13-Grafos/README.md) |
| 14 | [Representação de grafos](exemplos/14-RepresentacaoGrafos/README.md) |
| 15 | [Busca em largura (BFS)](exemplos/15-BuscaLargura/README.md) |
| 16 | [Busca em profundidade (DFS)](exemplos/16-BuscaProfundidade/README.md) |
| 17 | [Busca linear e binária](exemplos/17-Buscas/README.md) |
| 18 | [Bubble Sort](exemplos/18-BubbleSort/README.md) |
| 19 | [Selection Sort](exemplos/19-SelectionSort/README.md) |
| 20 | [Insertion Sort](exemplos/20-InsertionSort/README.md) |
| 21 | [Merge Sort](exemplos/21-MergeSort/README.md) |
| 22 | [Quick Sort](exemplos/22-QuickSort/README.md) |
| 23 | [Heap Sort](exemplos/23-HeapSort/README.md) |

## Conferir todos os exemplos

```sh
dotnet build EstruturaDeDados.sln --configuration Release
dotnet run --project validacao/Validacao.csproj --configuration Release --no-build -- Release
```

A validação executa cada demonstração, compara sua saída com `SaidaEsperada.txt` e executa também o modo `--verificar`. Uma falha encerra a validação com código diferente de zero. Não há dependência de framework de testes ou pacotes NuGet externos; a suíte é um aplicativo de verificação, executado com `dotnet run`, e não com `dotnet test`.

Para conferir somente um tema:

```sh
dotnet run --project exemplos/11-AVL/AVL.csproj -- --verificar
```

O workflow em `.github/workflows/validar.yml` compila e valida em Windows e Linux quando o código é enviado ao GitHub. O resultado remoto deve ser conferido na aba Actions; a existência do arquivo não significa que o workflow já rodou.

## Organização e origem

- `exemplos/`: um projeto por tema, com código, explicação e saída esperada.
- `validacao/`: executor das demonstrações e verificações.

Não há imagens, vídeos ou arquivos de publicação nesta solução; o foco é o código executável que acompanha a série.

## Sequência de ordenação concluída

Bubble Sort, Selection Sort, Insertion Sort, Merge Sort, Quick Sort e Heap Sort estão implementados e validados. O catálogo reúne 23 exemplos executáveis da série inteira.

Consulte o [comparativo das versões implementadas](docs/ComparativoOrdenacao.md), com tempo no pior caso, memória auxiliar, estabilidade e roteiro de prática.

## Acompanhe

[Instagram @mr.gonzatto](https://www.instagram.com/mr.gonzatto/).

## Repositório da série

https://github.com/mrgonzatto/estrutura-de-dados
