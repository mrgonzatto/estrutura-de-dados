# 08. Árvores binárias e percursos

A tem filhos B e C; B tem D e E; C tem somente o filho direito F. O percurso por níveis usa Queue<No>.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/08-Percursos/Percursos.csproj
dotnet run --project exemplos/08-Percursos/Percursos.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Código original de Exemplo_Percursos.cs; mantidos a árvore e os quatro percursos. Acrescidos testes para árvore vazia e saídas canônicas.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
