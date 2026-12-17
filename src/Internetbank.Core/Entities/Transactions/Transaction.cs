namespace Internetbank.Core.Entities.Transactions;

// en record för en transaktion (överföring, insättning eller uttag)
// använder record med init så en skapad transaktion inte ska kunna ändras i efterhand
public record Transaction
{
    public int Id { get; init; }
    // null vid insättning eftersom pengarna kommer utifrån
    public int? FromAccountId { get; init; }
    // null vid uttag eftersom pengarna går ut från banken
    public int? ToAccountId { get; init; }
    public string? ExternalSource { get; init; }
    public decimal Amount { get; init; }
    public DateTime TransactionDate { get; init; }
    public string? Message { get; init; }
    public string TransactionType { get; init; }
    // visar vem som gjorde transaktionen (antingen en kund eller en admin)
    public int? InitiatedByCustomerId { get; init; }
    public int? InitiatedByAdminId { get; init; }

    // tom konstruktor för Dapper
    private Transaction()
    {
        TransactionType = string.Empty;
    }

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