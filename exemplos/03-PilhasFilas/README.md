# 03. Pilhas e filas

A pilha retira primeiro o último que entrou; a fila retira primeiro o primeiro que entrou. TryPop e TryDequeue permitem tratar a coleção vazia sem lançar por esse motivo.

## Executar

Na raiz da solução:

```sh
dotnet run --project exemplos/03-PilhasFilas/PilhasFilas.csproj
dotnet run --project exemplos/03-PilhasFilas/PilhasFilas.csproj -- --verificar
```

O primeiro comando mostra a demonstração. O segundo também executa verificações de comportamento e lança erro se alguma falhar.

## Saída esperada

Veja [SaidaEsperada.txt](SaidaEsperada.txt). A saída é determinística; coleções sem contrato de ordem são ordenadas apenas para exibição quando necessário.

## Origem

Exemplo adaptado das ilustrações de livros empilhados e fila de atendimento. Nomes da fila foram criados para esta demonstração.

Este repositório usa .NET 10 e sintaxe C# 12. Alguns materiais visuais da série foram publicados com .NET 8; os exemplos aqui foram organizados para o alvo atual.

[Voltar ao índice](../../README.md).
