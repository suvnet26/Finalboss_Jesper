namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Interfaces;

public class AccountService : IAccountService
{
    private readonly IAccountRepo _accountRepo;
    private readonly ICustomerRepo _customerRepo;

    public AccountService(IAccountRepo accountRepo, ICustomerRepo customerRepo)
    {
        _accountRepo = accountRepo;
        _customerRepo = customerRepo;
    }

    public Account OpenAccount(int primaryOwnerId, string accountType)
    {
        throw new NotImplementedException();
    }

    public Account? GetById(int accountId)
    {
        throw new NotImplementedException();
    }

    public Account? GetByAccountNumber(string accountNumber)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Account> GetAccessibleAccounts(int customerId)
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
}
