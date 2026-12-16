namespace Internetbank.Core.Services;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Enums;
using Internetbank.Core.Interfaces;

// här ligger alla regler för vem som får dela konton, byta roller och ändra dagliga gränser
public class AccountPermissionService : IAccountPermissionService
{
    private readonly IAccountPermissionRepo _accountPermissionRepo;
    private readonly IAccountRepo _accountRepo;
    private readonly ICustomerRepo _customerRepo;
    private readonly IAdminRepo _adminRepo;

    public AccountPermissionService(
        IAccountPermissionRepo accountPermissionRepo,
        IAccountRepo accountRepo,
        ICustomerRepo customerRepo,
        IAdminRepo adminRepo)
    {
        _accountPermissionRepo = accountPermissionRepo;
        _accountRepo = accountRepo;
        _customerRepo = customerRepo;
        _adminRepo = adminRepo;
    }

    // --- Metoder när en kund gör ändringar ---

    // ger en annan kund tillgång till kontot (bara ägaren får göra detta)
    public AccountPermission GrantAccess(int accountId, int actingCustomerId, int targetCustomerId, Role role, decimal? dailyLimit = null)
    {
        Account account = GetRequiredAccount(accountId);
        ValidateCustomerCanManageAccount(account.Id, actingCustomerId);

        return GrantAccessInternal(account, targetCustomerId, role, dailyLimit);
    }

    public AccountPermission UpdateRole(int accountId, int actingCustomerId, int targetCustomerId, Role newRole)
    {
        Account account = GetRequiredAccount(accountId);
        ValidateCustomerCanManageAccount(account.Id, actingCustomerId);

        return UpdateRoleInternal(account, targetCustomerId, newRole);
    }

    public AccountPermission UpdateDailyLimit(int accountId, int actingCustomerId, int targetCustomerId, decimal? newDailyLimit)
    {
        Account account = GetRequiredAccount(accountId);
        ValidateCustomerCanUpdateDailyLimit(account.Id, actingCustomerId, targetCustomerId);

        return UpdateDailyLimitInternal(account.Id, targetCustomerId, newDailyLimit);
    }

    public void RevokeAccess(int accountId, int actingCustomerId, int targetCustomerId)
    {
        Account account = GetRequiredAccount(accountId);
        ValidateCustomerCanManageAccount(account.Id, actingCustomerId);

        RevokeAccessInternal(account, targetCustomerId);
    }

    // --- Metoder när en admin gör ändringar (kollar bara att adminen finns) ---

    public AccountPermission AdminGrantAccess(int accountId, int actingAdminId, int targetCustomerId, Role role, decimal? dailyLimit = null)
    {
        ValidateAdminExists(actingAdminId);
        Account account = GetRequiredAccount(accountId);

        return GrantAccessInternal(account, targetCustomerId, role, dailyLimit);
    }

    public AccountPermission AdminUpdateRole(int accountId, int actingAdminId, int targetCustomerId, Role newRole)
    {
        ValidateAdminExists(actingAdminId);
        Account account = GetRequiredAccount(accountId);

        return UpdateRoleInternal(account, targetCustomerId, newRole);
    }

    public AccountPermission AdminUpdateDailyLimit(int accountId, int actingAdminId, int targetCustomerId, decimal? newDailyLimit)
    {
        ValidateAdminExists(actingAdminId);
        Account account = GetRequiredAccount(accountId);

        return UpdateDailyLimitInternal(account.Id, targetCustomerId, newDailyLimit);
    }

    public void AdminRevokeAccess(int accountId, int actingAdminId, int targetCustomerId)
    {
        ValidateAdminExists(actingAdminId);
        Account account = GetRequiredAccount(accountId);

        RevokeAccessInternal(account, targetCustomerId);
    }

    // --- Hämta behörigheter ---

    public AccountPermission? GetPermission(int accountId, int customerId)
    {
        return _accountPermissionRepo.Get(accountId, customerId);
    }

    public IEnumerable<AccountPermission> GetPermissionsForAccount(int accountId)
    {
        return _accountPermissionRepo.GetByAccountId(accountId);
    }

    public IEnumerable<AccountPermission> GetPermissionsForCustomer(int customerId)
    {
        return _accountPermissionRepo.GetByCustomerId(customerId);
    }

    public bool HasAccess(int accountId, int customerId)
    {
        return _accountPermissionRepo.Get(accountId, customerId) is not null;
    }

    // --- Gemensam logik som både kund- och admin-metoderna använder så vi slipper duplicera kod ---

    private AccountPermission GrantAccessInternal(Account account, int targetCustomerId, Role role, decimal? dailyLimit)
    {
        ValidateAssignableRole(role);
        ValidateDailyLimit(dailyLimit);

        if (_customerRepo.GetById(targetCustomerId) is null)
            throw new InvalidOperationException("Kunden som ska läggas till hittades inte.");

        // kollar så kunden inte redan finns på kontot
        if (_accountPermissionRepo.Get(account.Id, targetCustomerId) is not null)
            throw new InvalidOperationException("Kunden har redan behörighet till detta konto.");

        var permission = new AccountPermission(targetCustomerId, account.Id, role, dailyLimit);
        _accountPermissionRepo.Add(permission);
        return permission;
    }

    private AccountPermission UpdateRoleInternal(Account account, int targetCustomerId, Role newRole)
    {
        ValidateAssignableRole(newRole);

        // huvudägaren får aldrig byta bort sin roll
        if (targetCustomerId == account.PrimaryOwnerId)
            throw new InvalidOperationException("Kontots huvudägare kan inte ändra roll.");

        AccountPermission permission = GetRequiredPermission(account.Id, targetCustomerId);
        permission.UpdateRole(newRole);
        _accountPermissionRepo.Update(permission);
        return permission;
    }

    private AccountPermission UpdateDailyLimitInternal(int accountId, int targetCustomerId, decimal? newDailyLimit)
    {
        ValidateDailyLimit(newDailyLimit);

        AccountPermission permission = GetRequiredPermission(accountId, targetCustomerId);
        permission.UpdateDailyLimit(newDailyLimit);
        _accountPermissionRepo.Update(permission);
        return permission;
    }

    private void RevokeAccessInternal(Account account, int targetCustomerId)
    {
        // huvudägaren ska inte kunna tas bort från sitt eget konto
        if (targetCustomerId == account.PrimaryOwnerId)
            throw new InvalidOperationException("Kontots huvudägare kan inte tas bort från kontot.");

        if (_accountPermissionRepo.Get(account.Id, targetCustomerId) is null)
            throw new InvalidOperationException("Kunden saknar behörighet till detta konto.");

        _accountPermissionRepo.Delete(account.Id, targetCustomerId);
    }

    // --- Hjälpmetoder för validering och behörighetskoll ---

    private Account GetRequiredAccount(int accountId)
    {
        return _accountRepo.GetById(accountId)
            ?? throw new InvalidOperationException("Kontot hittades inte.");
    }

    private AccountPermission GetRequiredPermission(int accountId, int customerId)
    {
        return _accountPermissionRepo.Get(accountId, customerId)
            ?? throw new InvalidOperationException("Kunden saknar behörighet till detta konto.");
    }

    // kollar så att kunden faktiskt är Owner (ägare) på kontot
    private void ValidateCustomerCanManageAccount(int accountId, int actingCustomerId)
    {
        AccountPermission? actorPermission = _accountPermissionRepo.Get(accountId, actingCustomerId);
        if (actorPermission is null || actorPermission.RoleId != Role.Owner)
            throw new UnauthorizedAccessException("Endast kontots ägare kan hantera behörigheter för detta konto.");
    }

    // ägare får ändra allas dagliga gräns, medägare får bara ändra sin egen, barn får inte ändra alls
    private void ValidateCustomerCanUpdateDailyLimit(int accountId, int actingCustomerId, int targetCustomerId)
    {
        AccountPermission? actorPermission = _accountPermissionRepo.Get(accountId, actingCustomerId);
        if (actorPermission is null)
            throw new UnauthorizedAccessException("Du saknar behörighet för detta konto.");

        if (actorPermission.RoleId == Role.Owner)
            return;

        if (actorPermission.RoleId == Role.CoOwner && actingCustomerId == targetCustomerId)
            return;

        throw new UnauthorizedAccessException(
            actorPermission.RoleId == Role.CoOwner
                ? "Som medägare kan du endast ändra din egen dagliga gräns."
                : "Du saknar behörighet att ändra daglig gräns för detta konto.");
    }

    private void ValidateAdminExists(int adminId)
    {
        if (_adminRepo.GetById(adminId) is null)
            throw new InvalidOperationException("Administratören hittades inte.");
    }

    // man kan bara ge rollerna Medägare eller Barn, det får bara finnas en huvudägare
    private static void ValidateAssignableRole(Role role)
    {
        if (!Enum.IsDefined(typeof(Role), role))
            throw new ArgumentOutOfRangeException(nameof(role), "Ogiltig roll angiven.");

        if (role == Role.Owner)
            throw new ArgumentException("Endast kontots huvudägare kan ha rollen Ägare. Välj Medägare eller Barn.", nameof(role));
    }

    private static void ValidateDailyLimit(decimal? dailyLimit)
    {
        if (dailyLimit is null)
            return;

        if (dailyLimit.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(dailyLimit), "Daglig gräns måste vara större än 0.");

        if (decimal.Round(dailyLimit.Value, 2) != dailyLimit.Value)
            throw new ArgumentException("Daglig gräns får ha högst två decimaler.", nameof(dailyLimit));
    }
}
