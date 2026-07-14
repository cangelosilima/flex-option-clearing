namespace B3.Opc;

public sealed record OpcHeader(
    string SystemId,
    int LineType,
    string GeneratingEntity,
    DateOnly OperationDate,
    string LayoutVersion)
{
    public static OpcHeader Create(string generatingEntity, DateOnly operationDate) =>
        new("OPC 00002", 0, generatingEntity, operationDate, "00002");
}

public sealed class OpcContract
{
    public string SystemId { get; init; } = "OPC 00002";
    public int LineType { get; init; } = 1;
    public int IndicatorType { get; init; }
    public string PartyAccount { get; init; } = "";
    public int PartyPosition { get; init; }
    public string? PartyClientTaxId { get; init; }
    public string CounterpartyAccount { get; init; } = "";
    public string? CounterpartyClientTaxId { get; init; }
    public char OptionType { get; init; }
    public DateOnly StartDate { get; init; }
    public DateOnly MaturityDate { get; init; }
    public string UnderlyingAsset { get; init; } = "";
    public decimal Quantity { get; init; }
    public decimal Strike { get; init; }
    public int ParameterValueType { get; init; }
    public DateOnly? PercentageReferenceDate { get; init; }
    public string? ExerciseType { get; init; }
    public string? QuotationType { get; init; }
    public bool ParametersInBrl { get; init; }
    public DateOnly? UnderlyingFixingDate { get; init; }
    public DateOnly? UnderlyingCurrencyFixingDate { get; init; }
    public bool QuantoOption { get; init; }
    public decimal? QuantoQuotation { get; init; }
    public string ParticipantControlNumber { get; init; } = "";
    public string? OperationCombination { get; init; }
    public decimal BaseValue { get; init; }
    public decimal? UnitPremium { get; init; }
    public decimal? TotalPremium { get; init; }
    public int? PremiumSettlementMode { get; init; }
    public string? PremiumSettlementAccount { get; init; }
    public bool PremiumForeignCurrency { get; init; }
    public DateOnly? PremiumCurrencyFixingDate { get; init; }
    public DateOnly? PremiumSettlementDate { get; init; }
    public decimal? Limiter { get; init; }
    public string? BarrierObservationPeriodicity { get; init; }
    public decimal? KnockInBarrier { get; init; }
    public int? KnockInDirection { get; init; }
    public string? KnockInQuotationType { get; init; }
    public decimal? KnockOutBarrier { get; init; }
    public int? KnockOutDirection { get; init; }
    public string? KnockOutQuotationType { get; init; }
    public int? KnockOutRebateSettlement { get; init; }
    public decimal? UnitRebate { get; init; }
    public decimal? HolderCommissionBrl { get; init; }
    public decimal? WriterCommissionBrl { get; init; }
    public string? IntermediaryAccount { get; init; }
    public int? CorporateActionsProtection { get; init; }
    public int? AsianAverage { get; init; }
    public int? VerificationDateCount { get; init; }
    public DateOnly? UnderlyingFixingInitialDate { get; init; }
    public DateOnly? UnderlyingFixingFinalDate { get; init; }
    public string? VcpUnderlyingAsset { get; init; }
    public string? VcpQuotationType { get; init; }
    public string? VcpInformationSource { get; init; }
    public string? VcpAssetCodeAtSource { get; init; }
    public string? VcpAssetCurrency { get; init; }
    public string? VcpAssetCurrencyQuotationType { get; init; }
    public string? VcpAssetCurrencyInformationSource { get; init; }
    public string? AdditionalInformation { get; init; }
    public decimal? InitialUnderlyingQuotationBrl { get; init; }
    public string? StrategyCode { get; init; }
    public bool ProportionalParameters { get; init; }
}

public sealed record OpcReferenceQuantity(
    string SystemId,
    int LineType,
    DateOnly UnderlyingFixingDate,
    DateOnly UnderlyingCurrencyFixingDate,
    decimal ReferenceQuantity);
