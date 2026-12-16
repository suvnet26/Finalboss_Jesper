namespace Internetbank.Core.Interfaces;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Enums;

public interface IAccountPermissionService
{
    // Customer-initiated permission management (Owner can manage all; CoOwner can update their own DailyLimit)
    AccountPermission GrantAccess(int accountId, int actingCustomerId, int targetCustomerId, Role role, decimal? dailyLimit = null);
    AccountPermission UpdateRole(int accountId, int actingCustomerId, int targetCustomerId, Role newRole);
    AccountPermission UpdateDailyLimit(int accountId, int actingCustomerId, int targetCustomerId, decimal? newDailyLimit);
    void RevokeAccess(int accountId, int actingCustomerId, int targetCustomerId);

    // Admin-initiated permission management (requires valid Admin)
    AccountPermission AdminGrantAccess(int accountId, int actingAdminId, int targetCustomerId, Role role, decimal? dailyLimit = null);
    AccountPermission AdminUpdateRole(int accountId, int actingAdminId, int targetCustomerId, Role newRole);
    AccountPermission AdminUpdateDailyLimit(int accountId, int actingAdminId, int targetCustomerId, decimal? newDailyLimit);
    void AdminRevokeAccess(int accountId, int actingAdminId, int targetCustomerId);

    // Queries
    AccountPermission? GetPermission(int accountId, int customerId);
    IEnumerable<AccountPermission> GetPermissionsForAccount(int accountId);
    IEnumerable<AccountPermission> GetPermissionsForCustomer(int customerId);
    bool HasAccess(int accountId, int customerId);
}
