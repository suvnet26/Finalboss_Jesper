namespace Internetbank.Core.Entities.Transactions;

public class Transaction
{
    public int Id { get; private set; }
    public int? FromAccountId { get; private set; }
    public int? ToAccountId { get; private set; }
    public string? ExternalSource { get; private set; }
    public decimal Amount { get; private set; }
    public DateTime TransactionDate { get; private set; }
    public string? Message { get; private set; }
    public string TransactionType { get; private set; }
    public int? InitiatedByCustomerId { get; private set; }
    public int? InitiatedByAdminId { get; private set; }

    private Transaction() { }

    public Transaction(int id, int? fromAccountId, int? toAccountId, string? externalSource, decimal amount, DateTime transactionDate, string? message, string transactionType, int? initiatedByCustomerId, int? initiatedByAdminId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(transactionType);
        Id = id;
        FromAccountId = fromAccountId;
        ToAccountId = toAccountId;
        ExternalSource = externalSource;
        Amount = amount;
        TransactionDate = transactionDate;
        Message = message;
        TransactionType = transactionType;
        InitiatedByCustomerId = initiatedByCustomerId;
        InitiatedByAdminId = initiatedByAdminId;
    }
}