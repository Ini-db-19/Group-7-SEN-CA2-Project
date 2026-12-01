using CurrencyApp.Logic;
using CurrencyApp.Models;

namespace CurrencyApp;

class Program
{
    private static readonly ConversionService service = new ConversionService();

    static void Main(string[] args)
    {
        while (true)
        {
            ShowMenu();

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DoConversion();
                    break;

                case "2":
                    DisplayHistory();
                    break;

                case "3":
                    ConfirmClearHistory();
                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3 or 4.");
                    break;
            }
        }
    }

    static void ShowMenu()
    {
        Console.WriteLine("\n=== Currency Converter ===");
        Console.WriteLine("1. Convert");
        Console.WriteLine("2. View History");
        Console.WriteLine("3. Clear History");
        Console.WriteLine("4. Exit");
        Console.Write("Choose: ");
    }

    static string ReadCurrency(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string code = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (service.ValidateCurrency(code, out string error))
            {
                return code;
            }
            else
            {
                Console.WriteLine(error);
            }
        }
    }

    static decimal ReadAmount()
    {
        while (true)
        {
            Console.Write("Amount: ");

            string input = Console.ReadLine() ?? "";

            if (service.TryValidateAmount(input, out decimal amount, out string error))
            {
                return amount;
            }
            else
            {
                Console.WriteLine(error);
            }
        }
    }

    static void DoConversion()
    {
        Console.WriteLine("Supported currencies: " + string.Join(", ", service.SupportedCurrencies));

        string fromCurrency;
        string toCurrency;

        while (true)
        {
            fromCurrency = ReadCurrency("From currency: ");
            toCurrency = ReadCurrency("To currency: ");

            if (service.ValidatePair(fromCurrency, toCurrency, out string error))
            {
                break;
            }

            Console.WriteLine(error);
        }

        decimal amount = ReadAmount();

        ConversionRecord record = service.Convert(amount, fromCurrency, toCurrency);

        Console.WriteLine($"{record.Amount} {record.FromCurrency} = {record.Result:F2} {record.ToCurrency} (rate {record.Rate:F4})");
    }

    static void DisplayHistory()
    {
        var history = service.GetHistory();

        if (history.Count == 0)
        {
            Console.WriteLine("No history yet.");
            return;
        }

        foreach (var record in history)
        {
            Console.WriteLine($"{record.Timestamp} | {record.Amount} {record.FromCurrency} -> {record.Result:F2} {record.ToCurrency}");
        }
    }

    static void ConfirmClearHistory()
    {
        while (true)
        {
            Console.Write("Clear all history? (y/n): ");

            string answer = (Console.ReadLine() ?? "").Trim().ToLower();

            if (answer == "y")
            {
                service.ClearHistory();
                Console.WriteLine("History cleared.");
                return;
            }
            else if (answer == "n")
            {
                Console.WriteLine("Clear cancelled.");
                return;
            }
            else
            {
                Console.WriteLine("Please enter y or n.");
            }
        }
    }
}