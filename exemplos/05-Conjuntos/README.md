# 05. Conjuntos

HashSet<T> mantém elementos únicos conforme o comparador. A ordenação usada na impressão é apenas de apresentação; não é um contrato de ordenação do HashSet.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/05-Conjuntos/Conjuntos.csproj
dotnet run --project exemplos/05-Conjuntos/Conjuntos.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Exemplo novo de apoio ao episódio de conjuntos; os valores foram escolhidos para tornar união e interseção visíveis.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
