namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Accounts;

public interface IAccountService
{
    Account OpenAccount(int primaryOwnerId, string accountType);
    Account? GetById(int accountId);
    Account? GetByAccountNumber(string accountNumber);
    IEnumerable<Account> GetAccessibleAccounts(int customerId);
    IEnumerable<Account> GetAll();
    IEnumerable<Account> Search(string searchTerm);
}