namespace Internetbank.Core.Interfaces;

using Internetbank.Core.Entities.Transactions;

public interface ITransactionService
{
    // Customer-initiated transactions (requires AccountPermission + respects DailyLimit)
    Transaction Transfer(int fromAccountId, int toAccountId, int initiatedByCustomerId, decimal amount, string? message = null);
    Transaction Deposit(int toAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null);
    Transaction Withdraw(int fromAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null);

    // Admin-initiated transactions (requires valid Admin; bypasses customer AccountPermission & DailyLimit)
    Transaction AdminTransfer(int fromAccountId, int toAccountId, int initiatedByAdminId, decimal amount, string? message = null);
    Transaction AdminDeposit(int toAccountId, int initiatedByAdminId, decimal amount, string externalSource, string? message = null);
    Transaction AdminWithdraw(int fromAccountId, int initiatedByAdminId, decimal amount, string externalSource, string? message = null);

    // Queries
    Transaction? GetById(int transactionId);
    IEnumerable<Transaction> GetAccountHistory(int accountId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetCustomerHistory(int customerId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetAdminHistory(int adminId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetAll(DateTime? from = null, DateTime? to = null);
    decimal? GetRemainingDailyLimit(int accountId, int customerId);
}
