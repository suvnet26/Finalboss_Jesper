namespace Internetbank.Core.Interfaces;

using Internetbank.Core.Entities.Transactions;

// interface för transaktioner som UI:t pratar med
public interface ITransactionService
{
    // transaktioner som en kund gör (kollar behörighet och daglig gräns)
    Transaction Transfer(int fromAccountId, int toAccountId, int initiatedByCustomerId, decimal amount, string? message = null);
    Transaction Deposit(int toAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null);
    Transaction Withdraw(int fromAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null);

    // transaktioner som en admin gör (behöver ingen kundbehörighet eller daglig gräns)
    Transaction AdminTransfer(int fromAccountId, int toAccountId, int initiatedByAdminId, decimal amount, string? message = null);
    Transaction AdminDeposit(int toAccountId, int initiatedByAdminId, decimal amount, string externalSource, string? message = null);
    Transaction AdminWithdraw(int fromAccountId, int initiatedByAdminId, decimal amount, string externalSource, string? message = null);

    // hämta historik och kolla hur mycket gräns som finns kvar
    Transaction? GetById(int transactionId);
    IEnumerable<Transaction> GetAccountHistory(int accountId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetCustomerHistory(int customerId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetAdminHistory(int adminId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetAll(DateTime? from = null, DateTime? to = null);
    decimal? GetRemainingDailyLimit(int accountId, int customerId);
}
