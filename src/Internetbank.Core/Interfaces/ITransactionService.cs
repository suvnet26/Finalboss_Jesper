namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Transactions;

public interface ITransactionService
{
    Transaction Transfer(int fromAccountId, int toAccountId, int initiatedByCustomerId, decimal amount, string? message = null);
    Transaction Deposit(int toAccountId, decimal amount, string externalSource, int? initiatedByCustomerId = null, string? message = null);
    Transaction Withdraw(int fromAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null);
    Transaction? GetById(int transactionId);
    IEnumerable<Transaction> GetAccountHistory(int accountId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetCustomerHistory(int customerId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetAll(DateTime? from = null, DateTime? to = null);
    decimal? GetRemainingDailyLimit(int accountId, int customerId);
}