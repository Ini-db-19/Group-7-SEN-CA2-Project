# Currency Converter (Group 7)

A console application written in C# that converts amounts between currencies using predefined sample exchange rates, validates user input and keeps a conversion history saved to a file.

Software Engineering group project, Group 7.

## Features
- Convert between NGN, USD, GBP and EUR
- Input validation with clear error messages
- Conversion history saved to a JSON file, kept after closing the app
- Clear history, with a y/n confirmation
- Menu-driven console interface

**Note:** the exchange rates are fixed sample rates for demonstration. They are not live rates.

| Currency | Rate per 1 USD |
|---|---|
| USD | 1 |
| NGN | 1500 |
| GBP | 0.79 |
| EUR | 0.92 |

## Validation rules
- The amount must be a number from 0.01 to 1,000,000,000
- The currency must be one of NGN, USD, GBP or EUR (not case sensitive)
- The source and target currencies must be different

## Requirements
- Windows with the [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Git

## How to run
```
git clone https://github.com/Ini-db-19/Group-7-SEN-CA2-Project.git
cd <repository folder>/src/CurrencyApp
dotnet run
```

## How to run the unit tests
From the repository's root folder:
```
dotnet test tests/CurrencyApp.Tests
```

## Project structure
```
src/CurrencyApp/       the application
    Program.cs         console menu (UI layer)
    Logic/             ConversionService, InputValidator, CurrencyConverter
    Models/            ConversionRecord
    Storage/           JsonStorage
tests/CurrencyApp.Tests/   xUnit unit tests
docs/                  report documents
diagrams/              UML and architecture diagrams
```

## Architecture
The code is split into three layers. The console UI (`Program`) only talks to `ConversionService`. The service uses `InputValidator` and `CurrencyConverter` for the logic, and `JsonStorage` to save and load history.

## History file
Conversion history is saved to `history.json`, next to the built program (in `src/CurrencyApp/bin/Debug/net10.0`). It is created automatically.

## Team
| Member | Role |
|---|---|
| Idowu Inioluwa | Project Lead and Lead C# Developer |
| Ohakaba Ebubechuckwu | Diagrams and Integration Tests|
| Apampa Oyindamola | Written Work and Testing |

## Demo video
https://drive.google.com/file/d/1pdTz3UpwSxtwjnigm6vUz1Jn8Us810W7/view?usp=sharing

## License
MIT. See the `LICENSE` file.