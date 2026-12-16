namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Interfaces;

// inte implementerad än, tänkt för att kunna skapa och hantera bankkort senare
public class DebitCardService : IDebitCardService
{
    private readonly IDebitCardRepo _debitCardRepo;
    private readonly IAccountRepo _accountRepo;
    private readonly IAccountPermissionRepo _accountPermissionRepo;
    private readonly ITransactionRepo _transactionRepo;

    public DebitCardService(
        IDebitCardRepo debitCardRepo,
        IAccountRepo accountRepo,
        IAccountPermissionRepo accountPermissionRepo,
        ITransactionRepo transactionRepo)
    {
        _debitCardRepo = debitCardRepo;
        _accountRepo = accountRepo;
        _accountPermissionRepo = accountPermissionRepo;
        _transactionRepo = transactionRepo;
    }

    public DebitCard IssueCard(int accountId, int customerId, decimal? dailyLimit = null, bool onlinePurchase = true, bool foreignPurchase = false)
    {
        throw new NotImplementedException();
    }

    public DebitCard? GetById(int cardId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<DebitCard> GetByCustomerId(int customerId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<DebitCard> GetByAccountId(int accountId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<DebitCard> GetAll()
    {
        throw new NotImplementedException();
    }

    public bool SetCardStatus(int cardId, bool enabled)
    {
        throw new NotImplementedException();
    }

    public bool SetOnlinePurchase(int cardId, bool enabled)
    {
        throw new NotImplementedException();
    }

    public bool SetForeignPurchase(int cardId, bool enabled)
    {
        throw new NotImplementedException();
    }

    public bool UpdateDailyLimit(int cardId, decimal? newDailyLimit)
    {
        throw new NotImplementedException();
    }

    public Transaction CardPurchase(int debitCardId, decimal amount, string merchant, bool isOnline = false, bool isForeign = false, string? message = null)
    {
        throw new NotImplementedException();
    }
}
