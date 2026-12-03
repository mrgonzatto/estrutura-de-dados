# 16 — Busca em profundidade (DFS)

Mantém o grafo dos episódios 14 e 15: vértices A–E, arestas não direcionadas AB, AC, BC, CD, DE. O grafo não tem pesos.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/16-BuscaProfundidade/BuscaProfundidade.csproj
dotnet run --project exemplos/16-BuscaProfundidade/BuscaProfundidade.csproj -- --verificar
```

Na cópia independente da entrega: `dotnet run --project BuscaProfundidade.csproj`.

## Funcionamento

A função local recursiva Visitar marca o vértice ao entrar, registra a descoberta e chama a si mesma para cada vizinho ainda não visitado. Ao terminar todos os vizinhos, registra a finalização e retorna à chamada anterior. O vetor Pai registra a árvore de descoberta e permite reconstruir um caminho, que pode não ser mínimo.

Com B antes de C na lista de A: descoberta A → B → C → D → E; finalização E → D → C → B → A. O caminho da árvore DFS de A até E tem quatro arestas, enquanto A → C → D → E tem apenas três. A ordem depende das listas de vizinhos. Neste grafo, DFS e BFS têm a mesma ordem de descoberta a partir de A, mas geram pais e caminhos diferentes.

Uma execução visita apenas vértices alcançáveis da origem. Para percorrer todo um grafo desconexo, seria necessário iniciar novas buscas nos vértices ainda não visitados. O exemplo também respeita listas direcionadas. Um destino inalcançável produz caminho vazio; a origem tem caminho unitário.

Com lista de adjacência, tempo O(V + E) e memória auxiliar O(V), incluindo a pilha de chamadas. A validação inicial percorre todas as listas. Recursão muito profunda pode esgotar a pilha; para grafos grandes e profundos, prefira uma implementação com pilha explícita. Este exemplo didático não implementa essa alternativa.

## Verificações

Modo --verificar: fecho transitivo independente de Warshall para todas as origens, arestas e unicidade dos caminhos, finalização dos filhos antes dos pais, retorno entre subárvores, ciclos, laços, duplicatas, vértice isolado, grafo desconexo, direção das arestas, ordem dos vizinhos e entradas inválidas.

O trecho do slide omite apenas o registro da finalização para concentrar a explicação no núcleo da busca; os vetores e listas já estão inicializados no exemplo completo.
