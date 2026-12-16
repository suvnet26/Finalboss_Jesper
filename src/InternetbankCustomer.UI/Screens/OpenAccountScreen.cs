namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

// låter en inloggad kund öppna ett nytt löne-, spar- eller ungdomskonto
public class OpenAccountScreen
{
    private readonly IAccountService _accountService;

    public OpenAccountScreen(IAccountService accountService)
    {
        _accountService = accountService;
    }

    public void Show(Customer customer)
    {
        ConsoleHelper.PrintHeader("Öppna ett nytt bankkonto");
        Console.WriteLine("Välj kontotyp:");
        Console.WriteLine("1. Lönekonto");
        Console.WriteLine("2. Sparkonto");
        Console.WriteLine("3. Ungdomskonto");
        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj ett alternativ: ");

        string? accountType = Console.ReadLine()?.Trim() switch
        {
            "1" => "Lönekonto",
            "2" => "Sparkonto",
            "3" => "Ungdomskonto",
            "0" => null,
            _ => string.Empty
        };

        if (accountType is null)
            return;

        if (accountType == string.Empty)
        {
            ConsoleHelper.Pause("Ogiltigt val. Tryck på valfri tangent för att återgå...");
            return;
        }

        try
        {
            Account newAccount = _accountService.OpenAccount(customer.Id, accountType);
            Console.WriteLine($"\nNytt {newAccount.AccountType} skapat!");
            Console.WriteLine($"Kontonummer: {newAccount.AccountNumber}");
            ConsoleHelper.Pause();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte öppna konto: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }
}
