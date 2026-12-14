namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Interfaces;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepo _transactionRepo;
    private readonly IAccountRepo _accountRepo;
    private readonly IAccountPermissionRepo _accountPermissionRepo;

    public TransactionService(
        ITransactionRepo transactionRepo,
        IAccountRepo accountRepo,
        IAccountPermissionRepo accountPermissionRepo)
    {
        _transactionRepo = transactionRepo;
        _accountRepo = accountRepo;
        _accountPermissionRepo = accountPermissionRepo;
    }

    public Transaction Transfer(int fromAccountId, int toAccountId, int initiatedByCustomerId, decimal amount, string? message = null)
    {
        throw new NotImplementedException();
    }

    public Transaction Deposit(int toAccountId, decimal amount, string externalSource, int? initiatedByCustomerId = null, string? message = null)
    {
        throw new NotImplementedException();
    }

    public Transaction Withdraw(int fromAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null)
    {
        throw new NotImplementedException();
    }

    public Transaction? GetById(int transactionId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Transaction> GetAccountHistory(int accountId, DateTime? from = null, DateTime? to = null)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Transaction> GetCustomerHistory(int customerId, DateTime? from = null, DateTime? to = null)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Transaction> GetAll(DateTime? from = null, DateTime? to = null)
    {
        throw new NotImplementedException();
    }

    public decimal? GetRemainingDailyLimit(int accountId, int customerId)
    {
        throw new NotImplementedException();
    }
}
