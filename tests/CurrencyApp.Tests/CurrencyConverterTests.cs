using CurrencyApp.Logic;
using CurrencyApp.Models;

namespace CurrencyApp.Tests;

public class CurrencyConverterTests
{
    [Fact]
    public void Convert_USDToNGN_Returns150000()
    {
        var converter = new CurrencyConverter();

        var record = converter.Convert(100m, "USD", "NGN");

        Assert.Equal(150000.00m, record.Result);
    }

    [Fact]
    public void Convert_USDToGBP_Returns79()
    {
        var converter = new CurrencyConverter();

        var record = converter.Convert(100m, "USD", "GBP");

        Assert.Equal(79.00m, record.Result);
    }

    [Fact]
    public void Convert_USDToEUR_Returns92()
    {
        var converter = new CurrencyConverter();

        var record = converter.Convert(100m, "USD", "EUR");

        Assert.Equal(92.00m, record.Result);
    }

    [Fact]
    public void Convert_GBPToNGN_Returns18_99()
    {
        var converter = new CurrencyConverter();

        var record = converter.Convert(0.01m, "GBP", "NGN");

        Assert.Equal(18.99m, record.Result);
    }

    [Fact]
    public void Convert_KeepsOriginalRecordDetails()
    {
        var converter = new CurrencyConverter();

        var record = converter.Convert(100m, "USD", "NGN");

        Assert.Equal(100m, record.Amount);
        Assert.Equal("USD", record.FromCurrency);
        Assert.Equal("NGN", record.ToCurrency);
    }

    [Fact]
    public void IsSupported_ChecksCurrencyCaseSensitively()
    {
        var converter = new CurrencyConverter();

        Assert.True(converter.IsSupported("USD"));
        Assert.False(converter.IsSupported("XYZ"));
        Assert.False(converter.IsSupported("usd"));
    }


    [Fact]
    public void ValidateCurrency_AcceptsNGN()
    {
        var converter = new CurrencyConverter();
        var validator = new InputValidator(converter);

        bool result = validator.ValidateCurrency("NGN", out string error);

        Assert.True(result);
        Assert.Equal("", error);
    }

    [Fact]
    public void ValidateCurrency_RejectsUnsupportedCurrency()
    {
        var converter = new CurrencyConverter();
        var validator = new InputValidator(converter);

        bool result = validator.ValidateCurrency("XYZ", out string error);

        Assert.False(result);
        Assert.True(!string.IsNullOrEmpty(error));
    }

    [Fact]
    public void TryValidateAmount_Accepts100()
    {
        var converter = new CurrencyConverter();
        var validator = new InputValidator(converter);

        bool result = validator.TryValidateAmount("100", out decimal amount, out string error);

        Assert.True(result);
        Assert.Equal(100m, amount);
        Assert.Equal("", error);
    }

    [Fact]
    public void TryValidateAmount_RejectsInvalidInputs()
    {
        var converter = new CurrencyConverter();
        var validator = new InputValidator(converter);

        Assert.False(validator.TryValidateAmount("abc", out decimal amount1, out string error1));
        Assert.False(validator.TryValidateAmount("", out decimal amount2, out string error2));
        Assert.False(validator.TryValidateAmount("0", out decimal amount3, out string error3));
        Assert.False(validator.TryValidateAmount("-5", out decimal amount4, out string error4));
        Assert.False(validator.TryValidateAmount("0.009", out decimal amount5, out string error5));
        Assert.False(validator.TryValidateAmount("1000000001", out decimal amount6, out string error6));
    }

    [Fact]
    public void TryValidateAmount_AcceptsMinimumAndMaximum()
    {
        var converter = new CurrencyConverter();
        var validator = new InputValidator(converter);

        Assert.True(validator.TryValidateAmount("0.01", out decimal amount1, out string error1));
        Assert.True(validator.TryValidateAmount("1000000000", out decimal amount2, out string error2));

        Assert.Equal(0.01m, amount1);
        Assert.Equal(1000000000m, amount2);
    }


    [Fact]
    public void ValidatePair_RejectsSameCurrencies()
    {
        var service = new ConversionService();

        bool result = service.ValidatePair("NGN", "NGN", out string error);

        Assert.False(result);
        Assert.True(!string.IsNullOrEmpty(error));
    }

    [Fact]
    public void ValidatePair_AcceptsDifferentCurrencies()
    {
        var service = new ConversionService();

        bool result = service.ValidatePair("USD", "NGN", out string error);

        Assert.True(result);
        Assert.Equal("", error);
    }
}
