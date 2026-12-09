namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Accounts;

public interface IAccountPermissionRepo
{
    void Add(AccountPermission permission);
    AccountPermission? Get(int accountId, int customerId);
    IEnumerable<AccountPermission> GetByAccountId(int accountId);
    IEnumerable<AccountPermission> GetByCustomerId(int customerId);
    void Update(AccountPermission permission);
    void Delete(int accountId, int customerId);
}