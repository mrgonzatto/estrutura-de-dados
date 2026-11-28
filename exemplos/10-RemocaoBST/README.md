# 10. Remoção em BST

Cobrem-se folha, nó com um filho e nó com dois filhos. O sucessor é copiado e sua ocorrência original é removida. Retornos são reatribuídos aos filhos e à raiz.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/10-RemocaoBST/RemocaoBST.csproj
dotnet run --project exemplos/10-RemocaoBST/RemocaoBST.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Código original de Exemplo_Remocao_BST.cs. Mesma sequência de remoção 30, 60 e 70; testes adicionais para raiz, vazio e operações intercaladas.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
