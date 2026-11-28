# 04. Dicionários

Chaves são únicas; valores podem se repetir. O indexador atualiza uma chave existente e pode inserir uma nova. Add lança se a chave já existir. TryGetValue trata ausência. O exemplo usa o comparador padrão de string.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/04-Dicionarios/Dicionarios.csproj
dotnet run --project exemplos/04-Dicionarios/Dicionarios.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Adaptado da capa e da descrição do episódio: placa ABC1D23 associada a Hatch azul. O código completo foi escrito para o repositório.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
