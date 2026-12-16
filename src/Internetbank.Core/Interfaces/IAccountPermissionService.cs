namespace Internetbank.Core.Interfaces;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Enums;

// interface som beskriver vad man kan göra med kontobehörigheter
public interface IAccountPermissionService
{
    // när en kund ändrar behörigheter (ägare får ändra allt, medägare får bara ändra sin egen gräns)
    AccountPermission GrantAccess(int accountId, int actingCustomerId, int targetCustomerId, Role role, decimal? dailyLimit = null);
    AccountPermission UpdateRole(int accountId, int actingCustomerId, int targetCustomerId, Role newRole);
    AccountPermission UpdateDailyLimit(int accountId, int actingCustomerId, int targetCustomerId, decimal? newDailyLimit);
    void RevokeAccess(int accountId, int actingCustomerId, int targetCustomerId);

    // när en admin ändrar behörigheter (kräver att admin finns i databasen)
    AccountPermission AdminGrantAccess(int accountId, int actingAdminId, int targetCustomerId, Role role, decimal? dailyLimit = null);
    AccountPermission AdminUpdateRole(int accountId, int actingAdminId, int targetCustomerId, Role newRole);
    AccountPermission AdminUpdateDailyLimit(int accountId, int actingAdminId, int targetCustomerId, decimal? newDailyLimit);
    void AdminRevokeAccess(int accountId, int actingAdminId, int targetCustomerId);

    // hämta-metoder (läser bara data)
    AccountPermission? GetPermission(int accountId, int customerId);
    IEnumerable<AccountPermission> GetPermissionsForAccount(int accountId);
    IEnumerable<AccountPermission> GetPermissionsForCustomer(int customerId);
    bool HasAccess(int accountId, int customerId);
}
