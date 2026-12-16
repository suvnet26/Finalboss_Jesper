namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

// skärmen för att föra över pengar mellan egna konton eller till någon annans kontonummer
public class TransferScreen
{
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;

    public TransferScreen(IAccountService accountService, ITransactionService transactionService)
    {
        _accountService = accountService;
        _transactionService = transactionService;
    }

    public void Show(Customer customer)
    {
        ConsoleHelper.PrintHeader("Överför pengar");

        List<Account> myAccounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();
        if (myAccounts.Count == 0)
        {
            ConsoleHelper.Pause("Du har inga konton än.");
            return;
        }

        // steg 1: välj vilket konto pengarna ska dras ifrån
        Account? fromAccount = ConsoleHelper.SelectAccount("Välj från-konto:", myAccounts);
        if (fromAccount is null)
            return;

        // visar hur mycket som är kvar av den dagliga gränsen om kunden har en sån
        ShowRemainingLimitIfSet(fromAccount.Id, customer.Id);

        // steg 2: välj mottagarkonto (eget konto eller ange kontonummer)
        Account? toAccount = PickRecipientAccount(myAccounts, fromAccount);
        if (toAccount is null)
            return;

        // steg 3: skriv in belopp och valfritt meddelande
        Console.WriteLine();
        decimal? amount = ConsoleHelper.ReadPositiveDecimal("Belopp i kr (0 för att avbryta): ");
        if (amount is null)
            return;

        string? message = ConsoleHelper.ReadOptional("Meddelande (valfritt, max 128 tecken): ");

        // steg 4: låt användaren dubbelkolla och bekräfta innan vi skickar
        Console.WriteLine("\n--- Bekräfta överföring ---");
        Console.WriteLine($"Från konto: [{fromAccount.AccountType}] {fromAccount.AccountNumber}");
        Console.WriteLine($"Till konto: [{toAccount.AccountType}] {toAccount.AccountNumber}");
        Console.WriteLine($"Belopp:     {amount.Value:N2} kr");
        if (message is not null)
            Console.WriteLine($"Meddelande: {message}");
        Console.WriteLine();

        if (!ConsoleHelper.Confirm("Genomför överföringen?"))
        {
            ConsoleHelper.Pause("Överföringen avbröts.");
            return;
        }

        // steg 5: kör överföringen via TransactionService och visa kvitto med nya saldot
        try
        {
            Transaction tx = _transactionService.Transfer(
                fromAccount.Id,
                toAccount.Id,
                customer.Id,
                amount.Value,
                message);

            Account? updatedAccount = _accountService.GetById(fromAccount.Id);

            Console.WriteLine("\nÖverföringen genomfördes!");
            Console.WriteLine($"Transaktions-ID: {tx.Id}");
            Console.WriteLine($"Datum:           {tx.TransactionDate:yyyy-MM-dd HH:mm:ss}");
            Console.WriteLine($"Belopp:          {tx.Amount:N2} kr");
            if (updatedAccount is not null)
                Console.WriteLine($"Nytt saldo:      {updatedAccount.Balance:N2} kr");

            ConsoleHelper.Pause();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nÖverföringen misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void ShowRemainingLimitIfSet(int accountId, int customerId)
    {
        decimal? remainingLimit = _transactionService.GetRemainingDailyLimit(accountId, customerId);
        if (remainingLimit.HasValue)
            Console.WriteLine($"\nKvarvarande daglig gräns idag: {remainingLimit.Value:N2} kr");
    }

    private Account? PickRecipientAccount(List<Account> myAccounts, Account fromAccount)
    {
        List<Account> otherOwnAccounts = myAccounts.Where(a => a.Id != fromAccount.Id).ToList();

        Console.WriteLine("\nVälj mottagare:");
        if (otherOwnAccounts.Count > 0)
            Console.WriteLine("1. Till ett av dina egna konton");
        Console.WriteLine("2. Till ett annat kontonummer");
        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj ett alternativ: ");

        string? choice = Console.ReadLine()?.Trim();

        if (choice == "1" && otherOwnAccounts.Count > 0)
            return ConsoleHelper.SelectAccount("\nVälj mottagarkonto:", otherOwnAccounts);

        if (choice == "2")
        {
            string accountNumber = ConsoleHelper.ReadRequired("\nAnge mottagarens kontonummer (t.ex. 8105-1234567): ");
            Account? target = _accountService.GetByAccountNumber(accountNumber);

            if (target is null)
            {
                ConsoleHelper.Pause("Inget konto hittades med det kontonumret.");
                return null;
            }

            if (target.Id == fromAccount.Id)
            {
                ConsoleHelper.Pause("Du kan inte överföra pengar till samma konto.");
                return null;
            }

            return target;
        }

        return null;
    }
}
