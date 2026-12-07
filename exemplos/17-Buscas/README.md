# 17 — Busca linear e binária

Busca pelo valor 42 no array `[4, 9, 15, 23, 31, 42, 56]`, com índices a partir de zero. Ambas retornam o índice 5; a linear consulta seis posições e a binária consulta duas (índices 3 e 5). O alvo 30 não existe e produz -1.

## Executar

Na raiz do repositório:

```sh
dotnet run --project exemplos/17-Buscas/Buscas.csproj
dotnet run --project exemplos/17-Buscas/Buscas.csproj -- --verificar
```

Na cópia independente da entrega: `dotnet run --project Buscas.csproj`.

## Contratos e implementação

- BuscaLinear funciona mesmo sem ordenação e retorna a primeira ocorrência.
- BuscaBinaria exige array crescente (não decrescente) e pode retornar qualquer ocorrência do alvo. Não ordena nem valida a ordenação dentro da função; esse é um contrato do chamador. Validar toda a ordenação a cada chamada acrescentaria O(n).
- Ambas retornam -1 quando o valor não existe; aceitam array vazio e rejeitam null.
- A fórmula `esquerda + (direita - esquerda) / 2` evita somar diretamente os dois índices.
- Os callbacks opcionais registram os índices consultados para a demonstração. Os trechos dos slides omitem essa instrumentação e a guarda de null, preservando o núcleo dos algoritmos.

## Custos

Em arrays com acesso por índice O(1), a linear tem pior caso O(n) e a binária O(log n). Ambas são iterativas e usam memória auxiliar O(1) no núcleo, sem contar o registro opcional da demonstração. A lista de consultas da demonstração ocupa O(n) para linear e O(log n) para binária no pior caso.

As contagens do exemplo medem posições consultadas, não todas as comparações ou operações de CPU. O tempo de ordenar os dados não está incluído. Ordenar antes tem custo, pode mudar os índices originais e pode não compensar para uma única consulta. Se a aplicação precisa do índice original, deve preservá-lo ao preparar os dados. A garantia de tempo da busca binária não se transfere diretamente para uma lista encadeada sem acesso aleatório eficiente.

## Validação

Compara com Array.IndexOf em arrays ordenados de tamanhos 0 a 64, com valores repetidos e alvos presentes e ausentes. Verifica contagens de consultas e limite logarítmico, extremos de int, array unitário, desordenado para linear, primeira ocorrência na linear, ocorrência intermediária na binária, rejeição de null e preservação dos dados. Confere também os traços exatos das imagens.
