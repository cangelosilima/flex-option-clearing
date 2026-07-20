# B3 OPC 00002 — Opções Flexíveis sem CCP

Implementação de referência para o arquivo **Registro de Contrato de Opção — OPC**, sem contraparte central.

## Fontes oficiais

- Manual de Operações — Opções Flexíveis sem CCP, atualização publicada em 04/05/2026.
- Layout em Implementação — Opções Flexíveis OPC, versão Maio/2025.

## Correção principal: BOVA11

No arquivo `OPC 00002`, o domínio publicado para `Tipo Indicador` é:

- `1` — Ações Internacionais
- `2` — Índices Internacionais
- `3` — Commodities
- `6` — VCP

Não existe `01 — ETF` nesse layout. Esse domínio pertence ao OCCP/com CCP e não deve ser reutilizado no OPC sem CCP.

Portanto, `BOVA11` não deve ser automaticamente associado ao código `1`: nesse arquivo, `1` significa **Ações Internacionais**, não ETF. A combinação `Tipo Indicador + Ativo Subjacente` deve ser validada com o arquivo público diário `AAAAMMDD_Ativos_Subjacentes.txt`, filtrando `Tipo IF = OPC`, e com os domínios publicados em `AAAAMMDD_Dominios_DERIVATIVOS_COE.txt`.

## Formato

- delimitado por `;`;
- header `OPC 00002`;
- linha principal tipo `1`, com 62 campos;
- linha complementar tipo `2` para datas e quantidades de referência.

Os formatos `X(n)` e `9(i)v9(d)` indicam tamanho máximo e escala; não representam posições físicas absolutas.

## Projetos

- `src/B3.Opc`: modelos, parser, serializer e validações;
- `tests/B3.Opc.Tests`: testes xUnit;
- `OPC-v00002-mapeamento.csv`: mapeamento ordinal dos 62 campos;
- `DePara_Opcoes_Flexiveis_Legado_OPC.csv`: de–para do layout legado.

## Executar

```bash
dotnet test B3.Opc.Layout.slnx
```

## Limitações deliberadas

Os ativos e domínios dinâmicos da B3 não são hard-coded. O consumidor deve integrar os arquivos públicos vigentes e o calendário institucional adotado pelo participante.
