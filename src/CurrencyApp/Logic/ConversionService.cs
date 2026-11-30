using CurrencyApp.Models;
using CurrencyApp.Storage;

namespace CurrencyApp.Logic;

public class ConversionService
{
    private readonly CurrencyConverter _converter;
    private readonly InputValidator _validator;
    private readonly JsonStorage _storage;

    public ConversionService()
    {
        _converter = new CurrencyConverter();
        _validator = new InputValidator(_converter);
        _storage = new JsonStorage();
    }

    public IEnumerable<string> SupportedCurrencies => _converter.SupportedCurrencies;

    public bool ValidateCurrency(string code, out string error)
    {
        return _validator.ValidateCurrency(code, out error);
    }

    public bool ValidatePair(string from, string to, out string error)
    {
        if (from == to)
        {
            error = "Source and target currencies must be different.";
            return false;
        }

        error = "";
        return true;
    }

    public bool TryValidateAmount(string input, out decimal amount, out string error)
    {
        return _validator.TryValidateAmount(input, out amount, out error);
    }

    public ConversionRecord Convert(decimal amount, string fromCurrency, string toCurrency)
    {
        ConversionRecord record = _converter.Convert(amount, fromCurrency, toCurrency);

        _storage.SaveRecord(record);

        return record;
    }

    public List<ConversionRecord> GetHistory()
    {
        return _storage.LoadHistory();
    }

    public void ClearHistory()
    {
        _storage.ClearHistory();
    }
}