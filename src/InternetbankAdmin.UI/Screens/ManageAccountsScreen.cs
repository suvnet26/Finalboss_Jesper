namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankAdmin.UI.Helpers;

public class ManageAccountsScreen
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;

    public ManageAccountsScreen(ICustomerService customerService, IAccountService accountService)
    {
        _customerService = customerService;
        _accountService = accountService;
    }

    public void Show()
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Hantera bankkonton");
            Console.WriteLine("1. Skapa bankkonto åt en kund");
            Console.WriteLine("2. Visa alla bankkonton för en kund");
            Console.WriteLine("0. Tillbaka");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    CreateAccountForCustomer();
                    break;

                case "2":
                    ViewCustomerAccounts();
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val. Tryck på valfri tangent...");
                    break;
            }
        }
    }

    private void CreateAccountForCustomer()
    {
        ConsoleHelper.PrintHeader("Skapa bankkonto åt kund");

        string ssn = ConsoleHelper.ReadRequired("Kundens personnummer (ÅÅÅÅMMDD-XXXX): ");
        Customer? customer = _customerService.GetBySsn(ssn);

        if (customer is null)
        {
            ConsoleHelper.Pause("Ingen kund hittades med det personnumret.");
            return;
        }

        Console.WriteLine($"\nVald kund: {customer.FName} {customer.LName} ({customer.SSN})");
        Console.WriteLine("\nVälj kontotyp:");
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
            ConsoleHelper.Pause("Ogiltigt val. Tryck på valfri tangent...");
            return;
        }

        try
        {
            Account newAccount = _accountService.OpenAccount(customer.Id, accountType);
            Console.WriteLine($"\nNytt {newAccount.AccountType} skapat åt {customer.FName} {customer.LName}!");
            Console.WriteLine($"Kontonummer: {newAccount.AccountNumber}");
            ConsoleHelper.Pause();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte öppna konto: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void ViewCustomerAccounts()
    {
        ConsoleHelper.PrintHeader("Visa kunds bankkonton");

        string ssn = ConsoleHelper.ReadRequired("Kundens personnummer (ÅÅÅÅMMDD-XXXX): ");
        Customer? customer = _customerService.GetBySsn(ssn);

        if (customer is null)
        {
            ConsoleHelper.Pause("Ingen kund hittades med det personnumret.");
            return;
        }

        Console.WriteLine($"\nKonton för {customer.FName} {customer.LName}:");
        List<Account> accounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();

        if (accounts.Count == 0)
        {
            Console.WriteLine("  (Inga bankkonton än)");
        }
        else
        {
            foreach (Account account in accounts)
            {
                Console.WriteLine($"  [{account.AccountType}] {account.AccountNumber}  |  Saldo: {account.Balance:N2} kr");
            }
        }

        ConsoleHelper.Pause();
    }
}
