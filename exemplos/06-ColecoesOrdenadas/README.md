# 06. Coleções ordenadas

SortedDictionary ordena pelas chaves, não pelos valores. SortedSet combina unicidade com ordenação pelo comparador.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/06-ColecoesOrdenadas/ColecoesOrdenadas.csproj
dotnet run --project exemplos/06-ColecoesOrdenadas/ColecoesOrdenadas.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Exemplo novo equivalente aos tipos citados no pacote de coleções ordenadas. Não foi encontrado .cs original no ZIP local desse tema.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
