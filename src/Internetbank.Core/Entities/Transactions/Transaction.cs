namespace Internetbank.Core.Entities.Transactions;

public record Transaction
{
    public int Id { get; init; }
    public int? FromAccountId { get; init; }
    public int? ToAccountId { get; init; }
    public string? ExternalSource { get; init; }
    public decimal Amount { get; init; }
    public DateTime TransactionDate { get; init; }
    public string? Message { get; init; }
    public string TransactionType { get; init; }
    public int? InitiatedByCustomerId { get; init; }
    public int? InitiatedByAdminId { get; init; }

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