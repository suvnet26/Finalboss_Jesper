namespace Internetbank.Core.Interfaces;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Enums;

public interface IAccountPermissionService
{
    bool GrantAccess(int accountId, int customerId, Role role, decimal? dailyLimit = null);
    bool UpdateRole(int accountId, int customerId, Role newRole);
    bool UpdateDailyLimit(int accountId, int customerId, decimal? newDailyLimit);
    bool RevokeAccess(int accountId, int customerId);
    AccountPermission? GetPermission(int accountId, int customerId);
    IEnumerable<AccountPermission> GetPermissionsForAccount(int accountId);
    bool HasAccess(int accountId, int customerId);
}
