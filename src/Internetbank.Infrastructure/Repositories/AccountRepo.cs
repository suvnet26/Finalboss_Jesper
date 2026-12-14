namespace Internetbank.Infrastructure.Repositories;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Interfaces;

public class AccountRepo : BaseRepo, IAccountRepo
{
    public AccountRepo(string connectionString) : base(connectionString) { }

    public int CreateWithOwnerPermission(Account account)
    {
        throw new NotImplementedException();
    }

    public Account? GetById(int id)
    {
        throw new NotImplementedException();
    }

    public Account? GetByAccountNumber(string accountNumber)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Account> GetByCustomerId(int customerId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Account> GetAll()
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Account> Search(string searchTerm)
    {
        throw new NotImplementedException();
    }

    public bool AccountNumberExists(string accountNumber)
    {
        throw new NotImplementedException();
    }
}
