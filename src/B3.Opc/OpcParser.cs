namespace B3.Opc;

public static class OpcParser
{
    public static OpcHeader ParseHeader(string line)
    {
        var f = Split(line, 5);
        var header = new OpcHeader(f[0], ParseInt(f[1], "ID Tipo de Linha"), f[2],
            OpcCodec.ParseDate(f[3], "Data"), f[4]);
        if (header.SystemId != "OPC 00002" || header.LineType != 0 || header.LayoutVersion != "00002")
            throw new OpcFormatException("Header", "Identificador, tipo de linha ou versão inválidos.");
        return header;
    }

    public static OpcContract ParseContract(string line)
    {
        var f = Split(line, 62);
        var c = new OpcContract
        {
            SystemId=f[0], LineType=ParseInt(f[1],"2 Tipo Linha"),
            IndicatorType=ParseInt(f[2],"3 Tipo Indicador"), PartyAccount=f[3],
            PartyPosition=ParseInt(f[4],"5 Posição"), PartyClientTaxId=Null(f[5]),
            CounterpartyAccount=f[6], CounterpartyClientTaxId=Null(f[7]),
            OptionType=ParseChar(f[8],"9 Tipo Opção"), StartDate=OpcCodec.ParseDate(f[9],"10 Data Início"),
            MaturityDate=OpcCodec.ParseDate(f[10],"11 Vencimento"), UnderlyingAsset=f[11],
            Quantity=OpcCodec.ParseDecimal(f[12],8,"13 Quantidade"),
            Strike=OpcCodec.ParseDecimal(f[13],8,"14 Strike"),
            ParameterValueType=ParseInt(f[14],"15 Tipo parâmetro"),
            PercentageReferenceDate=OpcCodec.ParseOptionalDate(f[15],"16 Data referência"),
            ExerciseType=Null(f[16]), QuotationType=Null(f[17]),
            ParametersInBrl=OpcCodec.ParseBoolS(f[18],"19 Parâmetros em reais"),
            UnderlyingFixingDate=OpcCodec.ParseOptionalDate(f[19],"20 Fixing ativo"),
            UnderlyingCurrencyFixingDate=OpcCodec.ParseOptionalDate(f[20],"21 Fixing moeda ativo"),
            QuantoOption=OpcCodec.ParseBoolS(f[21],"22 Quanto"),
            QuantoQuotation=OpcCodec.ParseOptionalDecimal(f[22],8,"23 Cotação quanto"),
            ParticipantControlNumber=f[23], OperationCombination=Null(f[24]),
            BaseValue=OpcCodec.ParseDecimal(f[25],2,"26 Valor Base"),
            UnitPremium=OpcCodec.ParseOptionalDecimal(f[26],8,"27 Prêmio Unitário"),
            TotalPremium=OpcCodec.ParseOptionalDecimal(f[27],2,"28 Prêmio Total"),
            PremiumSettlementMode=ParseOptionalInt(f[28],"29 Modalidade"),
            PremiumSettlementAccount=Null(f[29]),
            PremiumForeignCurrency=OpcCodec.ParseBoolS(f[30],"31 Prêmio moeda estrangeira"),
            PremiumCurrencyFixingDate=OpcCodec.ParseOptionalDate(f[31],"32 Fixing moeda prêmio"),
            PremiumSettlementDate=OpcCodec.ParseOptionalDate(f[32],"33 Liquidação prêmio"),
            Limiter=OpcCodec.ParseOptionalDecimal(f[33],8,"34 Limitador"),
            BarrierObservationPeriodicity=Null(f[34]),
            KnockInBarrier=OpcCodec.ParseOptionalDecimal(f[35],8,"36 KI"),
            KnockInDirection=ParseOptionalInt(f[36],"37 Direção KI"), KnockInQuotationType=Null(f[37]),
            KnockOutBarrier=OpcCodec.ParseOptionalDecimal(f[38],8,"39 KO"),
            KnockOutDirection=ParseOptionalInt(f[39],"40 Direção KO"), KnockOutQuotationType=Null(f[40]),
            KnockOutRebateSettlement=ParseOptionalInt(f[41],"42 Liquidação rebate"),
            UnitRebate=OpcCodec.ParseOptionalDecimal(f[42],8,"43 Rebate"),
            HolderCommissionBrl=OpcCodec.ParseOptionalDecimal(f[43],2,"44 Comissão titular"),
            WriterCommissionBrl=OpcCodec.ParseOptionalDecimal(f[44],2,"45 Comissão lançador"),
            IntermediaryAccount=Null(f[45]), CorporateActionsProtection=ParseOptionalInt(f[46],"47 Proventos"),
            AsianAverage=ParseOptionalInt(f[47],"48 Média asiática"),
            VerificationDateCount=ParseOptionalInt(f[48],"49 Qtde datas"),
            UnderlyingFixingInitialDate=OpcCodec.ParseOptionalDate(f[49],"50 Fixing inicial"),
            UnderlyingFixingFinalDate=OpcCodec.ParseOptionalDate(f[50],"51 Fixing final"),
            VcpUnderlyingAsset=Null(f[51]), VcpQuotationType=Null(f[52]), VcpInformationSource=Null(f[53]),
            VcpAssetCodeAtSource=Null(f[54]), VcpAssetCurrency=Null(f[55]),
            VcpAssetCurrencyQuotationType=Null(f[56]), VcpAssetCurrencyInformationSource=Null(f[57]),
            AdditionalInformation=Null(f[58]),
            InitialUnderlyingQuotationBrl=OpcCodec.ParseOptionalDecimal(f[59],8,"60 Cotação inicial"),
            StrategyCode=Null(f[60]),
            ProportionalParameters=OpcCodec.ParseBoolS(f[61],"62 Parâmetros Proporção")
        };
        OpcValidator.ThrowIfInvalid(c);
        return c;
    }

    private static string[] Split(string line, int expected)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(line);
        var f = line.TrimEnd('\r','\n').Split(';');
        if (f.Length == expected + 1 && f[^1] == "") f = f[..^1];
        if (f.Length != expected)
            throw new OpcFormatException("Linha", $"Esperadas {expected} colunas; recebidas {f.Length}.");
        return f;
    }
    private static string? Null(string value) => value.Length == 0 ? null : value;
    private static int ParseInt(string value,string field) =>
        int.TryParse(value,out var result) ? result : throw new OpcFormatException(field,$"Inteiro inválido: '{value}'.");
    private static int? ParseOptionalInt(string value,string field) => value.Length == 0 ? null : ParseInt(value,field);
    private static char ParseChar(string value,string field) => value.Length == 1 ? value[0] : throw new OpcFormatException(field,"Esperado um caractere.");
}
