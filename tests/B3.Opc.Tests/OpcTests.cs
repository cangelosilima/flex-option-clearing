using Xunit;

namespace B3.Opc.Tests;

public sealed class OpcTests
{
    private static OpcContract Valid() => new()
    {
        IndicatorType = 3,
        PartyAccount = "12345678",
        PartyPosition = 1,
        CounterpartyAccount = "87654321",
        OptionType = 'C',
        StartDate = new DateOnly(2026, 7, 14),
        MaturityDate = new DateOnly(2026, 12, 14),
        UnderlyingAsset = "OURO",
        Quantity = 100.25m,
        Strike = 500.12345678m,
        ParameterValueType = 1,
        ExerciseType = "2",
        QuotationType = "1",
        ParticipantControlNumber = "1234567890",
        BaseValue = 1000m,
        UnitPremium = 10.25m,
        PremiumSettlementMode = 2,
        PremiumSettlementDate = new DateOnly(2026, 7, 15),
        CorporateActionsProtection = 3,
        AdditionalInformation = "Teste",
        ProportionalParameters = false
    };

    [Fact]
    public void Header_round_trip()
    {
        var expected = OpcHeader.Create("BANCO TESTE", new DateOnly(2026, 7, 14));
        var line = OpcSerializer.Serialize(expected);
        Assert.Equal("OPC 00002;0;BANCO TESTE;20260714;00002;", line);
        Assert.Equal(expected, OpcParser.ParseHeader(line));
    }

    [Fact]
    public void Contract_round_trip_preserves_main_fields()
    {
        var expected = Valid();
        var line = OpcSerializer.Serialize(expected);
        Assert.Equal(63, line.Split(';').Length); // 62 campos + vazio após último ';'
        var actual = OpcParser.ParseContract(line);
        Assert.Equal(expected.Quantity, actual.Quantity);
        Assert.Equal(expected.Strike, actual.Strike);
        Assert.Equal(expected.StartDate, actual.StartDate);
        Assert.Equal(expected.ParticipantControlNumber, actual.ParticipantControlNumber);
    }

    [Fact]
    public void Percentage_parameters_require_reference_date()
    {
        var contract = Valid().with_changes(c => c.ParameterValueType = 2);
        var errors = OpcValidator.Validate(contract);
        Assert.Contains(errors, x => x.Field == "16 Data referência");
    }

    [Fact]
    public void Quanto_requires_positive_quotation()
    {
        var contract = Valid().with_changes(c => c.QuantoOption = true);
        Assert.Contains(OpcValidator.Validate(contract), x => x.Field == "23 Cotação Quanto");
    }

    [Fact]
    public void Call_limiter_must_exceed_strike()
    {
        var contract = Valid().with_changes(c => c.Limiter = 400m);
        Assert.Contains(OpcValidator.Validate(contract), x => x.Field == "34 Limitador");
    }

    [Fact]
    public void Semicolon_in_text_is_rejected()
    {
        var contract = Valid().with_changes(c => c.AdditionalInformation = "texto;inválido");
        Assert.Throws<OpcFormatException>(() => OpcSerializer.Serialize(contract));
    }
}

internal static class ContractMutation
{
    internal static OpcContract with_changes(this OpcContract source, Action<OpcContractBuilder> change)
    {
        var b = new OpcContractBuilder(source);
        change(b);
        return b.Build();
    }
}

internal sealed class OpcContractBuilder
{
    private readonly OpcContract _s;
    internal OpcContractBuilder(OpcContract s)
    {
        _s = s;
        ParameterValueType = s.ParameterValueType;
        QuantoOption = s.QuantoOption;
        Limiter = s.Limiter;
        AdditionalInformation = s.AdditionalInformation;
    }
    internal int ParameterValueType { get; set; }
    internal bool QuantoOption { get; set; }
    internal decimal? Limiter { get; set; }
    internal string? AdditionalInformation { get; set; }

    internal OpcContract Build() => new()
    {
        SystemId=_s.SystemId, LineType=_s.LineType, IndicatorType=_s.IndicatorType,
        PartyAccount=_s.PartyAccount, PartyPosition=_s.PartyPosition, PartyClientTaxId=_s.PartyClientTaxId,
        CounterpartyAccount=_s.CounterpartyAccount, CounterpartyClientTaxId=_s.CounterpartyClientTaxId,
        OptionType=_s.OptionType, StartDate=_s.StartDate, MaturityDate=_s.MaturityDate,
        UnderlyingAsset=_s.UnderlyingAsset, Quantity=_s.Quantity, Strike=_s.Strike,
        ParameterValueType=ParameterValueType,
        PercentageReferenceDate=_s.PercentageReferenceDate, ExerciseType=_s.ExerciseType,
        QuotationType=_s.QuotationType, ParametersInBrl=_s.ParametersInBrl,
        UnderlyingFixingDate=_s.UnderlyingFixingDate, UnderlyingCurrencyFixingDate=_s.UnderlyingCurrencyFixingDate,
        QuantoOption=QuantoOption, QuantoQuotation=_s.QuantoQuotation,
        ParticipantControlNumber=_s.ParticipantControlNumber, OperationCombination=_s.OperationCombination,
        BaseValue=_s.BaseValue, UnitPremium=_s.UnitPremium, TotalPremium=_s.TotalPremium,
        PremiumSettlementMode=_s.PremiumSettlementMode, PremiumSettlementAccount=_s.PremiumSettlementAccount,
        PremiumForeignCurrency=_s.PremiumForeignCurrency, PremiumCurrencyFixingDate=_s.PremiumCurrencyFixingDate,
        PremiumSettlementDate=_s.PremiumSettlementDate, Limiter=Limiter ?? _s.Limiter,
        BarrierObservationPeriodicity=_s.BarrierObservationPeriodicity, KnockInBarrier=_s.KnockInBarrier,
        KnockInDirection=_s.KnockInDirection, KnockInQuotationType=_s.KnockInQuotationType,
        KnockOutBarrier=_s.KnockOutBarrier, KnockOutDirection=_s.KnockOutDirection,
        KnockOutQuotationType=_s.KnockOutQuotationType, KnockOutRebateSettlement=_s.KnockOutRebateSettlement,
        UnitRebate=_s.UnitRebate, HolderCommissionBrl=_s.HolderCommissionBrl,
        WriterCommissionBrl=_s.WriterCommissionBrl, IntermediaryAccount=_s.IntermediaryAccount,
        CorporateActionsProtection=_s.CorporateActionsProtection, AsianAverage=_s.AsianAverage,
        VerificationDateCount=_s.VerificationDateCount, UnderlyingFixingInitialDate=_s.UnderlyingFixingInitialDate,
        UnderlyingFixingFinalDate=_s.UnderlyingFixingFinalDate, VcpUnderlyingAsset=_s.VcpUnderlyingAsset,
        VcpQuotationType=_s.VcpQuotationType, VcpInformationSource=_s.VcpInformationSource,
        VcpAssetCodeAtSource=_s.VcpAssetCodeAtSource, VcpAssetCurrency=_s.VcpAssetCurrency,
        VcpAssetCurrencyQuotationType=_s.VcpAssetCurrencyQuotationType,
        VcpAssetCurrencyInformationSource=_s.VcpAssetCurrencyInformationSource,
        AdditionalInformation=AdditionalInformation ?? _s.AdditionalInformation,
        InitialUnderlyingQuotationBrl=_s.InitialUnderlyingQuotationBrl, StrategyCode=_s.StrategyCode,
        ProportionalParameters=_s.ProportionalParameters
    };
}
