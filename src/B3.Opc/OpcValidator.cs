namespace B3.Opc;

public sealed record OpcValidationError(string Field, string Message);

public static class OpcValidator
{
    public static IReadOnlyList<OpcValidationError> Validate(OpcContract c)
    {
        var e = new List<OpcValidationError>();
        void Add(bool invalid, string field, string message) { if (invalid) e.Add(new(field,message)); }

        Add(c.SystemId != "OPC 00002", "1 ID do Sistema", "Deve ser 'OPC 00002'.");
        Add(c.LineType != 1, "2 ID Tipo de Linha", "Deve ser 1.");
        Add(c.IndicatorType is not (1 or 2 or 3 or 6), "3 Tipo Indicador", "Use 1, 2, 3 ou 6.");
        Add(c.PartyAccount.Length is < 1 or > 8 || !Digits(c.PartyAccount), "4 Parte", "Informe até 8 dígitos.");
        Add(c.PartyPosition is not (1 or 2), "5 Posição da Parte", "Use 1 ou 2.");
        Add(c.CounterpartyAccount.Length is < 1 or > 8 || !Digits(c.CounterpartyAccount), "7 Contraparte", "Informe até 8 dígitos.");
        Add(c.OptionType is not ('C' or 'P'), "9 Tipo de Opção", "Use C ou P.");
        Add(c.MaturityDate <= c.StartDate, "11 Vencimento", "Deve ser posterior à data de início.");
        Add(string.IsNullOrWhiteSpace(c.UnderlyingAsset) || c.UnderlyingAsset.Length > 10, "12 Ativo", "Obrigatório, máximo de 10 caracteres.");
        Add(c.Quantity <= 0, "13 Quantidade", "Deve ser maior que zero.");
        Add(c.Strike <= 0, "14 Strike", "Deve ser maior que zero.");
        Add(c.ParameterValueType is not (1 or 2), "15 Tipo dos parâmetros", "Use 1=Valor ou 2=Percentual.");
        Add(c.ParameterValueType == 2 && c.PercentageReferenceDate is null, "16 Data referência", "Obrigatória quando parâmetros são percentuais.");
        Add(c.QuantoOption && (c.QuantoQuotation is null or <= 0), "23 Cotação Quanto", "Obrigatória e maior que zero quando Opção Quanto=S.");
        Add(c.BaseValue <= 0, "26 Valor Base", "Deve ser maior que zero.");
        Add(c.UnitPremium is not null && c.TotalPremium is not null, "27/28 Prêmio", "Informe prêmio unitário ou total, não ambos.");
        Add(c.PremiumSettlementDate is not null &&
            (c.PremiumSettlementDate < c.StartDate || c.PremiumSettlementDate > c.MaturityDate),
            "33 Liquidação prêmio", "Deve estar entre início e vencimento.");
        Add(c.OptionType == 'C' && c.Limiter is not null && c.Limiter <= c.Strike, "34 Limitador", "Para Call, deve ser maior que o Strike.");
        Add(c.OptionType == 'P' && c.Limiter is not null && (c.Limiter <= 0 || c.Limiter >= c.Strike), "34 Limitador", "Para Put, deve ser maior que zero e menor que o Strike.");
        Add(c.KnockInBarrier is not null && c.KnockInBarrier <= 0, "36 KI", "Deve ser maior que zero.");
        Add(c.KnockInBarrier is not null && c.KnockInDirection is not (1 or 2), "37 Direção KI", "Obrigatória: 1=Alta ou 2=Baixa.");
        Add(c.KnockOutBarrier is not null && c.KnockOutBarrier <= 0, "39 KO", "Deve ser maior que zero.");
        Add(c.KnockOutBarrier is not null && c.KnockOutDirection is not (1 or 2), "40 Direção KO", "Obrigatória: 1=Alta ou 2=Baixa.");
        Add((c.KnockInBarrier is not null || c.KnockOutBarrier is not null) && (c.UnitRebate is null or <= 0),
            "43 Rebate", "Obrigatório e maior que zero quando houver KI ou KO.");
        Add(c.AdditionalInformation?.Length > 300, "59 Informações", "Máximo de 300 caracteres.");
        Add(c.StrategyCode?.Length > 11, "61 Estratégia", "Máximo de 11 caracteres.");
        Add(c.PartyClientTaxId is not null && !ValidTaxId(c.PartyClientTaxId), "6 CPF/CNPJ Parte", "Informe 11 ou 14 dígitos.");
        Add(c.CounterpartyClientTaxId is not null && !ValidTaxId(c.CounterpartyClientTaxId), "8 CPF/CNPJ Contraparte", "Informe 11 ou 14 dígitos.");
        Add(c.PartyClientTaxId is not null && c.PartyClientTaxId == c.CounterpartyClientTaxId,
            "6/8 CPF/CNPJ", "Titular e lançador não podem ter o mesmo CPF/CNPJ.");
        return e;
    }

    public static void ThrowIfInvalid(OpcContract c)
    {
        var errors = Validate(c);
        if (errors.Count > 0) throw new OpcValidationException(errors);
    }

    private static bool Digits(string s) => s.All(char.IsAsciiDigit);
    private static bool ValidTaxId(string s) => (s.Length is 11 or 14) && Digits(s);
}

public sealed class OpcValidationException(IReadOnlyList<OpcValidationError> errors)
    : Exception(string.Join(Environment.NewLine, errors.Select(x => $"{x.Field}: {x.Message}")))
{
    public IReadOnlyList<OpcValidationError> Errors { get; } = errors;
}
