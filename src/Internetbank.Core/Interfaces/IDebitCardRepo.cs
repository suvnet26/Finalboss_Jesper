namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Accounts;

public interface IDebitCardRepo
{
    int Create(DebitCard card);
    DebitCard? GetById(int id);
    DebitCard? GetByCardNumber(string cardNumber);
    IEnumerable<DebitCard> GetByCustomerId(int customerId);
    IEnumerable<DebitCard> GetByAccountId(int accountId);
    IEnumerable<DebitCard> GetAll();
    void Update(DebitCard card);
    bool CardNumberExists(string cardNumber);
}