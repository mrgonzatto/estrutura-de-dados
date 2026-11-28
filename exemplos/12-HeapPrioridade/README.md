# 12. Heap e fila de prioridade

As tarefas e prioridades são as mesmas das artes. Menor prioridade numérica sai primeiro; empates não têm garantia FIFO. Os diagramas usam heap binário didático, enquanto PriorityQueue do .NET usa heap quaternário. --verificar também confere os estados de inserção e remoção do heap binário.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/12-HeapPrioridade/HeapPrioridade.csproj
dotnet run --project exemplos/12-HeapPrioridade/HeapPrioridade.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Código original validado de Heap e Fila de Prioridade/Codigo/Exemplo.cs, retargetado para .NET 10.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
