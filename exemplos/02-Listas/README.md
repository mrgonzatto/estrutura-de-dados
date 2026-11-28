# 02. List<T> e LinkedList<T>

List<T> oferece acesso por índice e pode deslocar elementos ao inserir. LinkedList<T> representa nós ligados; localizar um nó não é acesso direto por índice. Inserir após um nó já conhecido custa O(1).

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/02-Listas/Listas.csproj
dotnet run --project exemplos/02-Listas/Listas.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Exemplo novo de apoio. A série menciona listas, List<T> e LinkedList<T>; não foi encontrado código-fonte original desse tema.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
