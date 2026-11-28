# 07. Introdução a árvores

Árvore geral de pastas: Projetos contém AppWeb e README.md; AppWeb contém Program.cs. A montagem é manual: o modelo não impede ciclos nem múltiplos pais automaticamente.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/07-Arvores/Arvores.csproj
dotnet run --project exemplos/07-Arvores/Arvores.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Código original recuperado de Exemplo_Arvore.cs no pacote local de árvores; acrescida verificação executável.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
