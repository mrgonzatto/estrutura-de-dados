# 13. Introdução a grafos

Grafo simples não direcionado com arestas AB, AC, BC, CD e DE. As variantes com direção e pesos são separadas. Não há BFS, DFS ou algoritmo de caminho mínimo nesta etapa. HashSet evita repetição; Order organiza a exibição.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/13-Grafos/Grafos.csproj
dotnet run --project exemplos/13-Grafos/Grafos.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Código original validado de Introducao a Grafos/Codigo/Exemplo.cs, retargetado para .NET 10.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
