# 11. Árvores AVL

Altura de vazio=0 e folha=1; FB=H(esquerda)-H(direita). Duplicatas são ignoradas. A remoção em AVL não faz parte deste episódio nem desta implementação. Os testes conferem ordenação, alturas e equilíbrio a cada inserção.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/11-AVL/AVL.csproj
dotnet run --project exemplos/11-AVL/AVL.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Implementação nova que completa os trechos do carrossel AVL: inserção, busca e quatro casos de rotação. Não é apresentada como um arquivo completo recuperado da entrega anterior.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
