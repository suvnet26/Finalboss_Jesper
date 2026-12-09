namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Transactions;

public interface IDebitCardService
{
    DebitCard IssueCard(int accountId, int customerId, decimal? dailyLimit = null, bool onlinePurchase = true, bool foreignPurchase = false);
    DebitCard? GetById(int cardId);
    IEnumerable<DebitCard> GetByCustomerId(int customerId);
    IEnumerable<DebitCard> GetByAccountId(int accountId);
    IEnumerable<DebitCard> GetAll();
    bool SetCardStatus(int cardId, bool enabled);
    bool SetOnlinePurchase(int cardId, bool enabled);
    bool SetForeignPurchase(int cardId, bool enabled);
    bool UpdateDailyLimit(int cardId, decimal? newDailyLimit);
    Transaction CardPurchase(int debitCardId, decimal amount, string merchant, bool isOnline = false, bool isForeign = false, string? message = null);
}