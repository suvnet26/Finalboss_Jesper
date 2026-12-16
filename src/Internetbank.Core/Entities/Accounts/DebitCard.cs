namespace Internetbank.Core.Entities.Accounts;

// modell för bankkort, förberedd för framtida kortfunktioner (spärra kort, onlineköp osv)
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

    public DebitCard( int accountId, int customerId, string cardNumber, DateTime expireDate, decimal? dailyLimit, bool onlinePurchase, bool foreignPurchase)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(accountId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);

        if (dailyLimit.HasValue)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dailyLimit.Value, nameof(dailyLimit));
        }

        AccountId = accountId;
        CustomerId = customerId;
        CardNumber = cardNumber;
        ExpireDate = expireDate;
        CardStatus = true;
        DailyLimit = dailyLimit;
        OnlinePurchase = onlinePurchase;
        ForeignPurchase = foreignPurchase;
    }

    public void UpdateDailyLimit(decimal? dailyLimit)
    {
        if (dailyLimit.HasValue)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dailyLimit.Value, nameof(dailyLimit));
        }
        DailyLimit = dailyLimit;
    }

    public void EnableOnlinePurchase()
    {
        OnlinePurchase = true;
    }

    public void DisableOnlinePurchase()
    {
        OnlinePurchase = false;
    }

    public void EnableForeignPurchase()
    {
        ForeignPurchase = true;
    }

    public void DisableForeignPurchase()
    {
        ForeignPurchase = false;
    }

    public void DisableCard()
    {
        CardStatus = false;
    }

    public void EnableCard()
    {
        CardStatus = true;
    }
}