namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

public class CustomerDashboardScreen
{
    private readonly IAccountService _accountService;
    private readonly OpenAccountScreen _openAccountScreen;

    public CustomerDashboardScreen(IAccountService accountService, OpenAccountScreen openAccountScreen)
    {
        _accountService = accountService;
        _openAccountScreen = openAccountScreen;
    }

    public void Show(Customer customer)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader($"Välkommen, {customer.FName} {customer.LName}");

            PrintAccounts(customer.Id);

            Console.WriteLine("\n--- Vad vill du göra? ---");
            Console.WriteLine("1. Överför pengar");
            Console.WriteLine("2. Sätt in / Ta ut pengar");
            Console.WriteLine("3. Visa transaktionshistorik");
            Console.WriteLine("4. Öppna ett nytt bankkonto");
            Console.WriteLine("5. Hantera betalkort och behörigheter");
            Console.WriteLine("6. Kontoinställningar och lösenord");
            Console.WriteLine("0. Logga ut");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "4":
                    _openAccountScreen.Show(customer);
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Funktionen är inte implementerad än. Tryck på valfri tangent...");
                    break;
            }
        }
    }

    private void PrintAccounts(int customerId)
    {
        Console.WriteLine("Dina konton:");

        try
        {
            List<Account> accounts = _accountService.GetAccessibleAccounts(customerId).ToList();

            if (accounts.Count == 0)
            {
                Console.WriteLine("  (Inga bankkonton än)");
                return;
            }

            foreach (Account account in accounts)
            {
                Console.WriteLine($"  [{account.AccountType}] {account.AccountNumber}  |  Saldo: {account.Balance:N2} kr");
            }
        }
        catch (NotImplementedException)
        {
            Console.WriteLine("  (Kontolistan är inte implementerad än)");
        }
    }
}
