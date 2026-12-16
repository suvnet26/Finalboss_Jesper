namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

// visar alla gamla transaktioner för ett valt konto med + eller - beroende på om pengarna kom in eller ut
public class TransactionHistoryScreen
{
    private readonly IAccountService _accountService;
    private readonly ITransactionService _transactionService;

    public TransactionHistoryScreen(IAccountService accountService, ITransactionService transactionService)
    {
        _accountService = accountService;
        _transactionService = transactionService;
    }

    public void Show(Customer customer)
    {
        ConsoleHelper.PrintHeader("Transaktionshistorik");

        List<Account> myAccounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();
        if (myAccounts.Count == 0)
        {
            ConsoleHelper.Pause("Du har inga konton än.");
            return;
        }

        Account? selected = ConsoleHelper.SelectAccount("Välj konto att visa historik för:", myAccounts);
        if (selected is null)
            return;

        List<Transaction> transactions = _transactionService.GetAccountHistory(selected.Id).ToList();

        ConsoleHelper.PrintHeader($"Historik — [{selected.AccountType}] {selected.AccountNumber}");
        Console.WriteLine($"Aktuellt saldo: {selected.Balance:N2} kr\n");

        if (transactions.Count == 0)
        {
            Console.WriteLine("  (Inga transaktioner än)");
            ConsoleHelper.Pause();
            return;
        }

        foreach (Transaction tx in transactions)
        {
            PrintTransactionRow(tx, selected.Id);
        }

        ConsoleHelper.Pause();
    }

    // skriver ut en snygg rad för varje transaktion och kollar om det är + (in) eller - (ut)
    private void PrintTransactionRow(Transaction tx, int currentAccountId)
    {
        bool isIncoming = tx.ToAccountId == currentAccountId;
        string sign = isIncoming ? "+" : "-";
        string details = GetCounterpartyText(tx, isIncoming);

        Console.Write($"  {tx.TransactionDate:yyyy-MM-dd HH:mm} | {tx.TransactionType,-10} | {sign}{tx.Amount,10:N2} kr | {details}");

        if (tx.Message is not null)
            Console.Write($" | \"{tx.Message}\"");

        if (tx.InitiatedByAdminId.HasValue)
            Console.Write(" [Admin]");

        Console.WriteLine();
    }

    private string GetCounterpartyText(Transaction tx, bool isIncoming)
    {
        if (tx.ExternalSource is not null)
            return $"Källa: {tx.ExternalSource}";

        int? otherAccountId = isIncoming ? tx.FromAccountId : tx.ToAccountId;
        if (otherAccountId is null)
            return "-";

        Account? otherAccount = _accountService.GetById(otherAccountId.Value);
        string accountNumber = otherAccount?.AccountNumber ?? $"Konto #{otherAccountId}";

        if (isIncoming)
            return $"Från: {accountNumber}";

        return $"Till: {accountNumber}";
    }
}
