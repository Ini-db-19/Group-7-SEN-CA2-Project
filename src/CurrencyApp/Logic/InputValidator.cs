namespace CurrencyApp.Logic;

public class InputValidator
{
    private readonly CurrencyConverter _converter;

    public InputValidator(CurrencyConverter converter)
    {
        _converter = converter;
    }

    public bool ValidateCurrency(string code, out string error)
    {
        if (!_converter.IsSupported(code))
        {
            error = "Unsupported currency. Please use NGN, USD, GBP or EUR.";
            return false;
        }

        error = "";
        return true;
    }

    public bool TryValidateAmount(string input, out decimal amount, out string error)
    {
        if (!decimal.TryParse(input, out amount))
        {
            error = "Invalid amount. Please enter a number.";
            return false;
        }

        if (amount < 0.01m)
        {
            error = "Invalid amount. The minimum amount is 0.01.";
            return false;
        }

        if (amount > 1000000000m)
        {
            error = "Invalid amount. The maximum amount is 1,000,000,000.";
            return false;
        }

        error = "";
        return true;
    }
}