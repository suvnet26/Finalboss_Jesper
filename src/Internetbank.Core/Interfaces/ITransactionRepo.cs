namespace Internetbank.Core.Interfaces;

using Internetbank.Core.Entities.Transactions;

public interface ITransactionRepo
{
    Transaction? GetById(int id);
    int ExecuteTransfer(Transaction transaction);
    int ExecuteDeposit(Transaction transaction);
    int ExecuteWithdrawal(Transaction transaction);
    IEnumerable<Transaction> GetByAccountId(int accountId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetByCustomerId(int customerId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetByAdminId(int adminId, DateTime? from = null, DateTime? to = null);
    IEnumerable<Transaction> GetAll(DateTime? from = null, DateTime? to = null);
    decimal GetDailyOutgoingTotal(int accountId, int customerId, DateOnly date, string? transactionType = null);
}
