# 09. Árvore binária de busca

Duplicatas são ignoradas. Busca e inserção custam O(h): O(log n) quando a altura é logarítmica e O(n) no pior caso degenerado.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/09-BST/BST.csproj
dotnet run --project exemplos/09-BST/BST.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Código original de Exemplo_BST.cs; acrescidos testes. Mesma inserção 50, 30, 70, 60, 80, 65.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
