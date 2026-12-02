# 15 — Busca em largura (BFS)

Grafo não direcionado, sem pesos, com vértices A–E e arestas AB, AC, BC, CD, DE. Mantém o grafo do episódio 14.

Partindo de A: ordem A, B, C, D, E; distâncias 0, 1, 1, 2, 3; caminho mínimo até E: A → C → D → E.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/15-BuscaLargura/BuscaLargura.csproj
dotnet run --project exemplos/15-BuscaLargura/BuscaLargura.csproj -- --verificar
```

Na cópia independente da entrega: `dotnet run --project BuscaLargura.csproj`.

## Como funciona

Uma `Queue<int>` mantém a ordem FIFO. O vértice é marcado ao entrar na fila, para evitar inserções repetidas. `Distancia` registra o número mínimo de arestas e `Pai` permite reconstruir um caminho mínimo. O valor -1 indica vértice inalcançável; o caminho até ele é vazio. A origem tem distância zero.

A ordem de visita e o caminho escolhido em empates dependem da ordem da lista de vizinhos. Distâncias mínimas são preservadas. Uma única execução visita apenas os vértices alcançáveis a partir da origem. O código também aceita grafos direcionados, respeitando a direção das listas.

Com lista de adjacência: tempo O(V + E), memória auxiliar O(V), além do armazenamento do grafo. A validação inicial das listas percorre todo o grafo. A garantia de caminho mínimo considera o número de arestas, em grafos sem pesos ou com pesos iguais; não minimiza custos com pesos diferentes.

## Verificações

Compara todas as distâncias do grafo A–E com Floyd–Warshall, verifica arestas de cada caminho, ciclos, laços, duplicatas, origem igual ao destino, vértice isolado, grafo desconexo, direção de arestas, empate e índices inválidos.
