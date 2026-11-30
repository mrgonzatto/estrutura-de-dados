# 14. Representação de grafos

O mesmo grafo do episódio anterior é representado por **lista de adjacência** e **matriz de adjacência**. Vértices A, B, C, D e E; arestas AB, AC, BC, CD e DE. O grafo é simples, não direcionado e sem pesos.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/14-RepresentacaoGrafos/RepresentacaoGrafos.csproj
dotnet run --project exemplos/14-RepresentacaoGrafos/RepresentacaoGrafos.csproj -- --verificar
```

Alvo .NET 10 e sintaxe C# 12. Abra a solução no Visual Studio 2026. O exemplo faz parte do catálogo usado pelo executor geral de validação.

## Mapeamento

Os índices 0, 1, 2, 3 e 4 representam A, B, C, D e E. Cada posição de `List<int>[]` contém os índices dos vizinhos do vértice. A matriz `bool[,]` possui uma célula para cada par; `true` significa aresta. Os zeros e uns impressos são uma forma de exibir os booleanos.

A ligação AB aparece em A e B nas listas e nas duas células simétricas da matriz. Portanto, cinco arestas geram dez entradas de vizinhos e dez células verdadeiras, em uma matriz com 25 células. Esses números não comparam bytes: tipos e objetos possuem tamanhos e custos de memória diferentes.

## Custos da implementação mostrada

| Operação | Listas com List<int>[] | Matriz com índices conhecidos |
| --- | --- | --- |
| Espaço da representação | O(V + E) | O(V²) |
| Consultar se u é vizinho de v | O(grau(u)) | O(1) |
| Enumerar todos os vizinhos de u | O(grau(u)) | O(V) |

Neste projeto a consulta na lista usa `List<int>.Contains`, que percorre os vizinhos. No episódio anterior usamos `HashSet`, cuja consulta tem custo médio esperado diferente. Não transfira o custo da lista simples para todas as implementações de adjacência.

A matriz é construída a partir das listas. A alocação e inicialização de V² booleanos custa O(V²), além da visita às entradas. Quando as duas representações são mantidas simultaneamente, o programa também mantém o espaço das duas; a tabela descreve cada representação isoladamente.

## Convenções e limites

- O literal contém todos os vértices e as duas pontas de cada aresta, sem duplicatas e sem laços.
- Um vértice isolado corresponde a uma lista vazia e linha/coluna sem arestas.
- A diagonal é zero porque este exemplo não possui laços, não por uma exigência de toda matriz de adjacência.
- Em um grafo direcionado a simetria não é obrigatória.
- Índices fora do intervalo precisam ser rejeitados antes do acesso; não há uma API geral de edição ou busca por rótulos neste exemplo.
- Uma matriz booleana não registra multiplicidade nem pesos. Essas extensões exigem outra modelagem.

## Validação

Veja [SaidaEsperada.txt](SaidaEsperada.txt). `--verificar` confere cada uma das 25 células contra uma referência explícita, equivalência com as listas, simetria, diagonal, graus, consulta de ausentes, recuperação das listas pela matriz, vazio, isolado, direção e limites de índices.

## Origem e material

Exemplo novo para o episódio Representação de grafos em C#, mantendo o grafo canônico da introdução. Código da série: https://github.com/mrgonzatto/estrutura-de-dados

Referência: [Cornell — Graph representations](https://courses.cs.cornell.edu/cs2112/2020fa/lectures/graphs/index.html).

[Voltar ao índice](../../README.md).
