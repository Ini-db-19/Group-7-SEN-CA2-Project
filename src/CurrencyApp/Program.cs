using CurrencyApp.Logic;
using CurrencyApp.Storage;

namespace CurrencyApp;

class Program
{
    private static readonly CurrencyConverter converter = new CurrencyConverter();
    private static readonly InputValidator validator = new InputValidator(converter);
    private static readonly JsonStorage storage = new JsonStorage();

    static void Main(string[] args)
    {
        while (true)
        {
            ShowMenu();



            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    string fromCurrency = ReadCurrency("From currency: ");
                    Console.WriteLine("You selected: " + fromCurrency);

                    decimal amount = ReadAmount();
                    Console.WriteLine("Amount entered: " + amount);
                    break;

                case "2":
                    Console.WriteLine("View history not built yet.");
                    break;

                case "3":
                    storage.ClearHistory();
                    Console.WriteLine("History cleared.");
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

            if (validator.ValidateCurrency(code, out string error))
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

            if (validator.TryValidateAmount(input, out decimal amount, out string error))
            {
                return amount;
            }
            else
            {
                Console.WriteLine(error);
            }
        }
    }

}