namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankAdmin.UI.Helpers;

// skärmen där admin kan göra insättningar, uttag, överföringar och kolla historik
public class ManageTransactionsScreen
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;

    public ManageTransactionsScreen(
        ICustomerService customerService,
        IAccountService accountService,
        ITransactionService transactionService)
    {
        _customerService = customerService;
        _accountService = accountService;
        _transactionService = transactionService;
    }

    public void Show(Admin admin)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Hantera och visa transaktioner");
            Console.WriteLine("1. Gör insättning på ett konto");
            Console.WriteLine("2. Gör uttag från ett konto");
            Console.WriteLine("3. Gör överföring mellan två konton");
            Console.WriteLine("4. Visa transaktionshistorik för ett konto");
            Console.WriteLine("5. Visa alla transaktioner");
            Console.WriteLine("0. Tillbaka");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    AdminDeposit(admin);
                    break;

                case "2":
                    AdminWithdraw(admin);
                    break;

                case "3":
                    AdminTransfer(admin);
                    break;

                case "4":
                    ViewAccountHistory();
                    break;

                case "5":
                    ViewAllTransactions();
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val.");
                    break;
            }
        }
    }

    // --- 1. Admin gör insättning ---

    private void AdminDeposit(Admin admin)
    {
        ConsoleHelper.PrintHeader("Administrativ insättning");

        Account? account = FindAccount("Välj mottagarkonto:");
        if (account is null)
            return;

        Console.WriteLine();
        decimal? amount = ConsoleHelper.ReadPositiveDecimal("Belopp i kr (0 för att avbryta): ");
        if (amount is null)
            return;

        string source = ConsoleHelper.ReadOptional("Källa (lämna tomt för 'Bankkontor'): ") ?? "Bankkontor";
        string? message = ConsoleHelper.ReadOptional("Meddelande (valfritt, max 128 tecken): ");

        Console.WriteLine("\n--- Bekräfta insättning ---");
        Console.WriteLine($"Konto:      [{account.AccountType}] {account.AccountNumber}");
        Console.WriteLine($"Källa:      {source}");
        Console.WriteLine($"Belopp:     {amount.Value:N2} kr");
        if (message is not null)
            Console.WriteLine($"Meddelande: {message}");
        Console.WriteLine($"Admin:      {admin.FName} {admin.LName}\n");

        if (!ConsoleHelper.Confirm("Genomför insättningen?"))
        {
            ConsoleHelper.Pause("Insättningen avbröts.");
            return;
        }

        try
        {
            Transaction tx = _transactionService.AdminDeposit(account.Id, admin.Id, amount.Value, source, message);
            PrintSingleAccountReceipt("Insättningen genomfördes!", tx, account.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nInsättningen misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    // --- 2. Admin gör uttag ---

    private void AdminWithdraw(Admin admin)
    {
        ConsoleHelper.PrintHeader("Administrativt uttag");

        Account? account = FindAccount("Välj konto för uttag:");
        if (account is null)
            return;

        Console.WriteLine();
        decimal? amount = ConsoleHelper.ReadPositiveDecimal("Belopp i kr (0 för att avbryta): ");
        if (amount is null)
            return;

        string source = ConsoleHelper.ReadOptional("Källa (lämna tomt för 'Bankkontor'): ") ?? "Bankkontor";
        string? message = ConsoleHelper.ReadOptional("Meddelande (valfritt, max 128 tecken): ");

        Console.WriteLine("\n--- Bekräfta uttag ---");
        Console.WriteLine($"Konto:      [{account.AccountType}] {account.AccountNumber} (Saldo: {account.Balance:N2} kr)");
        Console.WriteLine($"Källa:      {source}");
        Console.WriteLine($"Belopp:     {amount.Value:N2} kr");
        if (message is not null)
            Console.WriteLine($"Meddelande: {message}");
        Console.WriteLine($"Admin:      {admin.FName} {admin.LName}\n");

        if (!ConsoleHelper.Confirm("Genomför uttaget?"))
        {
            ConsoleHelper.Pause("Uttaget avbröts.");
            return;
        }

        try
        {
            Transaction tx = _transactionService.AdminWithdraw(account.Id, admin.Id, amount.Value, source, message);
            PrintSingleAccountReceipt("Uttaget genomfördes!", tx, account.Id);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nUttaget misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    // --- 3. Admin gör överföring ---

    private void AdminTransfer(Admin admin)
    {
        ConsoleHelper.PrintHeader("Administrativ överföring");

        Account? fromAccount = FindAccount("Välj avsändarkonto:");
        if (fromAccount is null)
            return;

        Console.WriteLine();
        Account? toAccount = FindAccount("Välj mottagarkonto:");
        if (toAccount is null)
            return;

        Console.WriteLine();
        decimal? amount = ConsoleHelper.ReadPositiveDecimal("Belopp i kr (0 för att avbryta): ");
        if (amount is null)
            return;

        string? message = ConsoleHelper.ReadOptional("Meddelande (valfritt, max 128 tecken): ");

        Console.WriteLine("\n--- Bekräfta överföring ---");
        Console.WriteLine($"Från konto: [{fromAccount.AccountType}] {fromAccount.AccountNumber} (Saldo: {fromAccount.Balance:N2} kr)");
        Console.WriteLine($"Till konto: [{toAccount.AccountType}] {toAccount.AccountNumber}");
        Console.WriteLine($"Belopp:     {amount.Value:N2} kr");
        if (message is not null)
            Console.WriteLine($"Meddelande: {message}");
        Console.WriteLine($"Admin:      {admin.FName} {admin.LName}\n");

        if (!ConsoleHelper.Confirm("Genomför överföringen?"))
        {
            ConsoleHelper.Pause("Överföringen avbröts.");
            return;
        }

        try
        {
            Transaction tx = _transactionService.AdminTransfer(fromAccount.Id, toAccount.Id, admin.Id, amount.Value, message);
            Account? updatedFrom = _accountService.GetById(fromAccount.Id);
            Account? updatedTo = _accountService.GetById(toAccount.Id);

            Console.WriteLine("\nÖverföringen genomfördes!");
            Console.WriteLine($"Transaktions-ID:       {tx.Id}");
            Console.WriteLine($"Belopp:                {tx.Amount:N2} kr");
            if (updatedFrom is not null)
                Console.WriteLine($"Nytt saldo avsändare:  {updatedFrom.Balance:N2} kr");
            if (updatedTo is not null)
                Console.WriteLine($"Nytt saldo mottagare:  {updatedTo.Balance:N2} kr");

            ConsoleHelper.Pause();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nÖverföringen misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    // --- 4 & 5. Visa historik ---

    private void ViewAccountHistory()
    {
        ConsoleHelper.PrintHeader("Transaktionshistorik för konto");

        Account? account = FindAccount("Hitta konto:");
        if (account is null)
            return;

        List<Transaction> transactions = _transactionService.GetAccountHistory(account.Id).ToList();

        ConsoleHelper.PrintHeader($"Historik — [{account.AccountType}] {account.AccountNumber}");
        Console.WriteLine($"Aktuellt saldo: {account.Balance:N2} kr\n");

        PrintTransactionList(transactions);
        ConsoleHelper.Pause();
    }

    private void ViewAllTransactions()
    {
        ConsoleHelper.PrintHeader("Alla transaktioner");

        List<Transaction> transactions = _transactionService.GetAll().ToList();
        PrintTransactionList(transactions);
        ConsoleHelper.Pause();
    }

    // --- Hjälpmetoder för att hitta konton ---

    private Account? FindAccount(string heading)
    {
        Console.WriteLine(heading);
        Console.WriteLine("1. Sök via kontonummer");
        Console.WriteLine("2. Sök via kundens personnummer");
        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj ett alternativ: ");

        return Console.ReadLine()?.Trim() switch
        {
            "1" => FindAccountByNumber(),
            "2" => FindAccountByCustomerSsn(),
            _ => null
        };
    }

    private Account? FindAccountByNumber()
    {
        string accountNumber = ConsoleHelper.ReadRequired("Kontonummer (t.ex. 8105-1234567): ");
        Account? account = _accountService.GetByAccountNumber(accountNumber);

        if (account is null)
            ConsoleHelper.Pause("Inget konto hittades med det kontonumret.");

        return account;
    }

    private Account? FindAccountByCustomerSsn()
    {
        string ssn = ConsoleHelper.ReadRequired("Kundens personnummer (ÅÅÅÅMMDD-XXXX): ");
        Customer? customer = _customerService.GetBySsn(ssn);

        if (customer is null)
        {
            ConsoleHelper.Pause("Ingen kund hittades med det personnumret.");
            return null;
        }

        List<Account> accounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();
        if (accounts.Count == 0)
        {
            ConsoleHelper.Pause("Kunden har inga konton.");
            return null;
        }

        return ConsoleHelper.SelectAccount($"\nKonton för {customer.FName} {customer.LName}:", accounts);
    }

    // --- Hjälpmetoder för utskrift av kvitto och transaktionslista ---

    private void PrintSingleAccountReceipt(string heading, Transaction tx, int accountId)
    {
        Account? updated = _accountService.GetById(accountId);

        Console.WriteLine($"\n{heading}");
        Console.WriteLine($"Transaktions-ID: {tx.Id}");
        Console.WriteLine($"Belopp:          {tx.Amount:N2} kr");
        if (updated is not null)
            Console.WriteLine($"Nytt saldo:      {updated.Balance:N2} kr");

        ConsoleHelper.Pause();
    }

    private void PrintTransactionList(List<Transaction> transactions)
    {
        if (transactions.Count == 0)
        {
            Console.WriteLine("  (Inga transaktioner hittades)");
            return;
        }

        foreach (Transaction tx in transactions)
        {
            string from = GetAccountOrSourceLabel(tx.FromAccountId, tx.ExternalSource);
            string to = GetAccountOrSourceLabel(tx.ToAccountId, tx.ExternalSource);
            string actor = GetInitiatorLabel(tx);

            Console.Write($"  #{tx.Id} | {tx.TransactionDate:yyyy-MM-dd HH:mm} | {tx.TransactionType,-10} | {tx.Amount,10:N2} kr | {from} -> {to} | {actor}");

            if (tx.Message is not null)
                Console.Write($" | \"{tx.Message}\"");

            Console.WriteLine();
        }
    }

    private string GetAccountOrSourceLabel(int? accountId, string? externalSource)
    {
        if (accountId.HasValue)
        {
            Account? account = _accountService.GetById(accountId.Value);
            return account?.AccountNumber ?? $"#{accountId.Value}";
        }

        return externalSource ?? "-";
    }

    private static string GetInitiatorLabel(Transaction tx)
    {
        if (tx.InitiatedByAdminId.HasValue)
            return $"Admin #{tx.InitiatedByAdminId.Value}";

        if (tx.InitiatedByCustomerId.HasValue)
            return $"Kund #{tx.InitiatedByCustomerId.Value}";

        return "System";
    }
}
