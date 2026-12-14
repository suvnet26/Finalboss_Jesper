namespace Internetbank.Core.Services;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Enums;
using Internetbank.Core.Interfaces;

public class AccountPermissionService : IAccountPermissionService
{
    private readonly IAccountPermissionRepo _accountPermissionRepo;
    private readonly IAccountRepo _accountRepo;
    private readonly ICustomerRepo _customerRepo;

    public AccountPermissionService(
        IAccountPermissionRepo accountPermissionRepo,
        IAccountRepo accountRepo,
        ICustomerRepo customerRepo)
    {
        _accountPermissionRepo = accountPermissionRepo;
        _accountRepo = accountRepo;
        _customerRepo = customerRepo;
    }

    public bool GrantAccess(int accountId, int customerId, Role role, decimal? dailyLimit = null)
    {
        throw new NotImplementedException();
    }

    public bool UpdateRole(int accountId, int customerId, Role newRole)
    {
        throw new NotImplementedException();
    }

    public bool UpdateDailyLimit(int accountId, int customerId, decimal? newDailyLimit)
    {
        throw new NotImplementedException();
    }

    public bool RevokeAccess(int accountId, int customerId)
    {
        throw new NotImplementedException();
    }

    public AccountPermission? GetPermission(int accountId, int customerId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<AccountPermission> GetPermissionsForAccount(int accountId)
    {
        throw new NotImplementedException();
    }

    public bool HasAccess(int accountId, int customerId)
    {
        throw new NotImplementedException();
    }
}
