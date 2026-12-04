namespace Internetbank.Core;

public class DebitCard
{
    public int Id { get; private set; }
    public int AccountId { get; private set; }
    public int CustomerId { get; private set; }
    public string CardNumber { get; private set; }
    public DateTime ExpireDate { get; private set; }
    public bool CardStatus { get; private set; }
    public decimal? DailyLimit { get; private set; }
    public bool OnlinePurchase { get; private set; }
    public bool ForeignPurchase { get; private set; }

    private DebitCard() { }

    public DebitCard(int id, int accountId, int customerId, string cardNumber, DateOnly expireDate, bool cardStatus, decimal dailyLimit, bool onlinePurchase, bool foreignPurchase)
    {
        Id = id;
        AccountId = accountId;
        CustomerId = customerId;
        CardNumber = cardNumber;
        ExpireDate = expireDate;
        CardStatus = cardStatus;
        DailyLimit = dailyLimit;
        OnlinePurchase = onlinePurchase;
        ForeignPurchase = foreignPurchase;
    }
}