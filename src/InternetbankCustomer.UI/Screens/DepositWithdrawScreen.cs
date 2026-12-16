namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

// skärmen för att sätta in eller ta ut pengar (t.ex. via Swish, Bankomat eller bankkontor)
public class DepositWithdrawScreen
{
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;

    public DepositWithdrawScreen(IAccountService accountService, ITransactionService transactionService)
    {
        _accountService = accountService;
        _transactionService = transactionService;
    }

    public void Show(Customer customer)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Sätt in / Ta ut pengar");
            Console.WriteLine("1. Sätt in pengar");
            Console.WriteLine("2. Ta ut pengar");
            Console.WriteLine("0. Tillbaka");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    MakeDeposit(customer);
                    break;

                case "2":
                    MakeWithdrawal(customer);
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val.");
                    break;
            }
        }
    }

    private void MakeDeposit(Customer customer)
    {
        ConsoleHelper.PrintHeader("Sätt in pengar");

        List<Account> myAccounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();
        if (myAccounts.Count == 0)
        {
            ConsoleHelper.Pause("Du har inga konton än.");
            return;
        }

        Account? account = ConsoleHelper.SelectAccount("Välj konto att sätta in pengar på:", myAccounts);
        if (account is null)
            return;

        string? source = SelectExternalSource();
        if (source is null)
            return;

        Console.WriteLine();
        decimal? amount = ConsoleHelper.ReadPositiveDecimal("Belopp i kr (0 för att avbryta): ");
        if (amount is null)
            return;

        string? message = ConsoleHelper.ReadOptional("Meddelande (valfritt, max 128 tecken): ");

        Console.WriteLine("\n--- Bekräfta insättning ---");
        Console.WriteLine($"Konto:      [{account.AccountType}] {account.AccountNumber}");
        Console.WriteLine($"Källa:      {source}");
        Console.WriteLine($"Belopp:     {amount.Value:N2} kr");
        if (message is not null)
            Console.WriteLine($"Meddelande: {message}");
        Console.WriteLine();

        if (!ConsoleHelper.Confirm("Genomför insättningen?"))
        {
            ConsoleHelper.Pause("Insättningen avbröts.");
            return;
        }

        try
        {
            Transaction tx = _transactionService.Deposit(account.Id, customer.Id, amount.Value, source, message);
            PrintReceipt("Insättningen genomfördes!", tx, account.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nInsättningen misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void MakeWithdrawal(Customer customer)
    {
        ConsoleHelper.PrintHeader("Ta ut pengar");

        List<Account> myAccounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();
        if (myAccounts.Count == 0)
        {
            ConsoleHelper.Pause("Du har inga konton än.");
            return;
        }

        Account? account = ConsoleHelper.SelectAccount("Välj konto att ta ut pengar från:", myAccounts);
        if (account is null)
            return;

        decimal? remainingLimit = _transactionService.GetRemainingDailyLimit(account.Id, customer.Id);
        if (remainingLimit.HasValue)
            Console.WriteLine($"\nKvarvarande daglig gräns idag: {remainingLimit.Value:N2} kr");

        string? source = SelectExternalSource();
        if (source is null)
            return;

        Console.WriteLine();
        decimal? amount = ConsoleHelper.ReadPositiveDecimal("Belopp i kr (0 för att avbryta): ");
        if (amount is null)
            return;

        string? message = ConsoleHelper.ReadOptional("Meddelande (valfritt, max 128 tecken): ");

        Console.WriteLine("\n--- Bekräfta uttag ---");
        Console.WriteLine($"Konto:      [{account.AccountType}] {account.AccountNumber}");
        Console.WriteLine($"Källa:      {source}");
        Console.WriteLine($"Belopp:     {amount.Value:N2} kr");
        if (message is not null)
            Console.WriteLine($"Meddelande: {message}");
        Console.WriteLine();

        if (!ConsoleHelper.Confirm("Genomför uttaget?"))
        {
            ConsoleHelper.Pause("Uttaget avbröts.");
            return;
        }

        try
        {
            Transaction tx = _transactionService.Withdraw(account.Id, customer.Id, amount.Value, source, message);
            PrintReceipt("Uttaget genomfördes!", tx, account.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nUttaget misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void PrintReceipt(string heading, Transaction tx, int accountId)
    {
        Account? updatedAccount = _accountService.GetById(accountId);

        Console.WriteLine($"\n{heading}");
        Console.WriteLine($"Transaktions-ID: {tx.Id}");
        Console.WriteLine($"Datum:           {tx.TransactionDate:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"Belopp:          {tx.Amount:N2} kr");
        if (updatedAccount is not null)
            Console.WriteLine($"Nytt saldo:      {updatedAccount.Balance:N2} kr");

        ConsoleHelper.Pause();
    }

    private static string? SelectExternalSource()
    {
        Console.WriteLine("\nVälj källa:");
        Console.WriteLine("1. Bankomat");
        Console.WriteLine("2. Swish");
        Console.WriteLine("3. Bankkontor / Kontant");
        Console.WriteLine("4. Annan källa");
        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj ett alternativ: ");

        return Console.ReadLine()?.Trim() switch
        {
            "1" => "Bankomat",
            "2" => "Swish",
            "3" => "Bankkontor",
            "4" => ConsoleHelper.ReadRequired("Ange källa: "),
            _ => null
        };
    }
}
