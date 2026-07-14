# B3 OPC — layout 00002

Implementação de referência para o arquivo **Registro de Contrato de Opção – OPC**.

## Ponto essencial

O arquivo oficial é delimitado por `;`, não fixed-width. Os formatos `X(n)` e
`9(i)v9(d)` definem tamanho máximo e escala, mas não posições físicas absolutas.

## Projetos

- `src/B3.Opc`: modelos, parser, serializer e validações.
- `tests/B3.Opc.Tests`: testes xUnit.
- `OPC-v00002-mapeamento.csv`: mapeamento ordinal dos 62 campos da linha tipo 1.

## Executar

```bash
dotnet test B3.Opc.Layout.slnx
```

## Decimais

A implementação interpreta `v` como decimal implícito. Exemplo:
`123.45` em `9(14)v9(2)` é serializado como `12345`.

## Limitações deliberadas

Os domínios dinâmicos publicados diariamente pela B3 não estão hard-coded.
A validação de dia útil também deve ser integrada ao calendário institucional
adotado pelo participante.
