namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Accounts;

public interface IAccountRepo
{
    int CreateWithOwnerPermission(Account account);
    Account? GetById(int id);
    Account? GetByAccountNumber(string accountNumber);
    IEnumerable<Account> GetByCustomerId(int customerId);
    IEnumerable<Account> GetAll();
    IEnumerable<Account> Search(string searchTerm);
    bool AccountNumberExists(string accountNumber);
}