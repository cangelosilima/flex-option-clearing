using System.Globalization;

namespace B3.Opc;

internal static class OpcCodec
{
    internal static string Date(DateOnly value) => value.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
    internal static string Date(DateOnly? value) => value is null ? "" : Date(value.Value);

    internal static DateOnly ParseDate(string value, string field) =>
        DateOnly.TryParseExact(value, "yyyyMMdd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var result)
            ? result
            : throw new OpcFormatException(field, $"Data inválida: '{value}'. Esperado AAAAMMDD.");

    internal static DateOnly? ParseOptionalDate(string value, string field) =>
        string.IsNullOrEmpty(value) ? null : ParseDate(value, field);

    // A notação 9(i)v9(d) representa decimal implícito: apenas dígitos, sem separador.
    internal static string Decimal(decimal value, int integerDigits, int decimalDigits)
    {
        if (value < 0) throw new ArgumentOutOfRangeException(nameof(value), "O layout OPC não admite sinal.");
        decimal factor = Pow10(decimalDigits);
        decimal scaled = decimal.Round(value * factor, 0, MidpointRounding.AwayFromZero);
        var raw = scaled.ToString("0", CultureInfo.InvariantCulture);
        var max = integerDigits + decimalDigits;
        if (raw.Length > max)
            throw new OverflowException($"Valor {value} excede 9({integerDigits})v9({decimalDigits}).");
        return raw.PadLeft(decimalDigits + 1, '0');
    }

    internal static string Decimal(decimal? value, int integerDigits, int decimalDigits) =>
        value is null ? "" : Decimal(value.Value, integerDigits, decimalDigits);

    internal static decimal ParseDecimal(string value, int decimalDigits, string field)
    {
        if (value.Length == 0 || value.Any(c => !char.IsAsciiDigit(c)))
            throw new OpcFormatException(field, $"Valor numérico inválido: '{value}'.");
        var raw = decimal.Parse(value, CultureInfo.InvariantCulture);
        return raw / Pow10(decimalDigits);
    }

    internal static decimal? ParseOptionalDecimal(string value, int decimalDigits, string field) =>
        string.IsNullOrEmpty(value) ? null : ParseDecimal(value, decimalDigits, field);

    internal static string BoolS(bool value) => value ? "S" : "";
    internal static bool ParseBoolS(string value, string field) =>
        value switch { "" => false, "S" => true, _ => throw new OpcFormatException(field, "Use 'S' ou vazio.") };

    internal static string Text(string? value, int max, string field)
    {
        value ??= "";
        if (value.Contains(';') || value.Contains('\r') || value.Contains('\n'))
            throw new OpcFormatException(field, "O valor não pode conter ';' nem quebra de linha.");
        if (value.Length > max)
            throw new OpcFormatException(field, $"Tamanho máximo: {max}; recebido: {value.Length}.");
        return value;
    }

    private static decimal Pow10(int exponent)
    {
        decimal result = 1;
        for (var i = 0; i < exponent; i++) result *= 10;
        return result;
    }
}

public sealed class OpcFormatException(string field, string message)
    : FormatException($"{field}: {message}")
{
    public string Field { get; } = field;
}
