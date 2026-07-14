namespace B3.Opc;

public static class OpcSerializer
{
    public static string Serialize(OpcHeader h)
    {
        ArgumentNullException.ThrowIfNull(h);
        var values = new[]
        {
            OpcCodec.Text(h.SystemId, 10, "ID do Sistema"),
            h.LineType.ToString(),
            OpcCodec.Text(h.GeneratingEntity, 20, "Entidade"),
            OpcCodec.Date(h.OperationDate),
            OpcCodec.Text(h.LayoutVersion, 5, "Controle de Versão")
        };
        return string.Join(';', values) + ';';
    }

    public static string Serialize(OpcContract c)
    {
        ArgumentNullException.ThrowIfNull(c);
        OpcValidator.ThrowIfInvalid(c);
        var v = new string[]
        {
            OpcCodec.Text(c.SystemId,10,"1 ID do Sistema"), c.LineType.ToString(),
            c.IndicatorType.ToString(), OpcCodec.Text(c.PartyAccount,8,"4 Parte"),
            c.PartyPosition.ToString(), OpcCodec.Text(c.PartyClientTaxId,14,"6 CPF/CNPJ Parte"),
            OpcCodec.Text(c.CounterpartyAccount,8,"7 Contraparte"),
            OpcCodec.Text(c.CounterpartyClientTaxId,14,"8 CPF/CNPJ Contraparte"),
            c.OptionType.ToString(), OpcCodec.Date(c.StartDate), OpcCodec.Date(c.MaturityDate),
            OpcCodec.Text(c.UnderlyingAsset,10,"12 Ativo Subjacente"),
            OpcCodec.Decimal(c.Quantity,14,8), OpcCodec.Decimal(c.Strike,10,8),
            c.ParameterValueType.ToString(), OpcCodec.Date(c.PercentageReferenceDate),
            c.ExerciseType ?? "", c.QuotationType ?? "", OpcCodec.BoolS(c.ParametersInBrl),
            OpcCodec.Date(c.UnderlyingFixingDate), OpcCodec.Date(c.UnderlyingCurrencyFixingDate),
            OpcCodec.BoolS(c.QuantoOption), OpcCodec.Decimal(c.QuantoQuotation,10,8),
            OpcCodec.Text(c.ParticipantControlNumber,10,"24 Meu número"),
            OpcCodec.Text(c.OperationCombination,20,"25 Combinação"),
            OpcCodec.Decimal(c.BaseValue,14,2), OpcCodec.Decimal(c.UnitPremium,10,8),
            OpcCodec.Decimal(c.TotalPremium,10,2), c.PremiumSettlementMode?.ToString() ?? "",
            OpcCodec.Text(c.PremiumSettlementAccount,8,"30 Conta liquidante"),
            OpcCodec.BoolS(c.PremiumForeignCurrency), OpcCodec.Date(c.PremiumCurrencyFixingDate),
            OpcCodec.Date(c.PremiumSettlementDate), OpcCodec.Decimal(c.Limiter,14,8),
            c.BarrierObservationPeriodicity ?? "", OpcCodec.Decimal(c.KnockInBarrier,14,8),
            c.KnockInDirection?.ToString() ?? "", c.KnockInQuotationType ?? "",
            OpcCodec.Decimal(c.KnockOutBarrier,14,8), c.KnockOutDirection?.ToString() ?? "",
            c.KnockOutQuotationType ?? "", c.KnockOutRebateSettlement?.ToString() ?? "",
            OpcCodec.Decimal(c.UnitRebate,10,8), OpcCodec.Decimal(c.HolderCommissionBrl,11,2),
            OpcCodec.Decimal(c.WriterCommissionBrl,11,2),
            OpcCodec.Text(c.IntermediaryAccount,8,"46 Conta intermediador"),
            c.CorporateActionsProtection?.ToString() ?? "", c.AsianAverage?.ToString() ?? "",
            c.VerificationDateCount?.ToString() ?? "", OpcCodec.Date(c.UnderlyingFixingInitialDate),
            OpcCodec.Date(c.UnderlyingFixingFinalDate), c.VcpUnderlyingAsset ?? "",
            c.VcpQuotationType ?? "", c.VcpInformationSource ?? "", c.VcpAssetCodeAtSource ?? "",
            c.VcpAssetCurrency ?? "", c.VcpAssetCurrencyQuotationType ?? "",
            c.VcpAssetCurrencyInformationSource ?? "",
            OpcCodec.Text(c.AdditionalInformation,300,"59 Informações Complementares"),
            OpcCodec.Decimal(c.InitialUnderlyingQuotationBrl,10,8),
            OpcCodec.Text(c.StrategyCode,11,"61 Código da Estratégia"),
            OpcCodec.BoolS(c.ProportionalParameters)
        };
        return string.Join(';', v) + ';';
    }
}
