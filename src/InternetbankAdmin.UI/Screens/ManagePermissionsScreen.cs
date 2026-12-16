namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Enums;
using Internetbank.Core.Interfaces;
using InternetbankAdmin.UI.Helpers;

// låter en admin söka upp ett konto och lägga till/ta bort användare, byta roller eller ändra daglig gräns
public class ManagePermissionsScreen
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly IAccountPermissionService _accountPermissionService;

    public ManagePermissionsScreen(
        ICustomerService customerService,
        IAccountService accountService,
        IAccountPermissionService accountPermissionService)
    {
        _customerService = customerService;
        _accountService = accountService;
        _accountPermissionService = accountPermissionService;
    }

    public void Show(Admin admin)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Hantera kontobehörigheter");

            Account? account = FindAccount("Hitta konto att hantera:");
            if (account is null)
                return;

            ManageAccountPermissions(admin, account);
        }
    }

    private void ManageAccountPermissions(Admin admin, Account account)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader($"Behörigheter — [{account.AccountType}] {account.AccountNumber}");
            Console.WriteLine($"Saldo: {account.Balance:N2} kr\n");

            List<AccountPermission> permissions = _accountPermissionService
                .GetPermissionsForAccount(account.Id)
                .ToList();

            PrintPermissions(permissions, account.PrimaryOwnerId);

            Console.WriteLine("\n--- Vad vill du göra? ---");
            Console.WriteLine("1. Lägg till användare på kontot");
            Console.WriteLine("2. Ta bort användare från kontot");
            Console.WriteLine("3. Ändra roll för användare");
            Console.WriteLine("4. Sätt / uppdatera daglig gräns");
            Console.WriteLine("5. Ta bort daglig gräns");
            Console.WriteLine("0. Tillbaka");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    AddUser(admin, account);
                    break;

                case "2":
                    RemoveUser(admin, account, permissions);
                    break;

                case "3":
                    ChangeUserRole(admin, account, permissions);
                    break;

                case "4":
                    SetOrUpdateDailyLimit(admin, account, permissions);
                    break;

                case "5":
                    RemoveDailyLimit(admin, account, permissions);
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val.");
                    break;
            }
        }
    }

    private void AddUser(Admin admin, Account account)
    {
        ConsoleHelper.PrintHeader($"Lägg till användare — {account.AccountNumber}");

        string ssn = ConsoleHelper.ReadRequired("Personnummer för kunden som ska läggas till (ÅÅÅÅMMDD-XXXX): ");
        Customer? target = _customerService.GetBySsn(ssn);

        if (target is null)
        {
            ConsoleHelper.Pause("Ingen kund hittades med det personnumret.");
            return;
        }

        Console.WriteLine($"\nVald kund: {target.FName} {target.LName} ({target.SSN})");

        Role? role = SelectAssignableRole();
        if (role is null)
            return;

        decimal? dailyLimit = null;
        if (ConsoleHelper.Confirm("\nVill du sätta en daglig gräns?"))
        {
            dailyLimit = ConsoleHelper.ReadPositiveDecimal("Daglig gräns i kr (0 för att avbryta): ");
            if (dailyLimit is null)
                return;
        }

        Console.WriteLine("\n--- Bekräfta behörighet ---");
        Console.WriteLine($"Konto:        [{account.AccountType}] {account.AccountNumber}");
        Console.WriteLine($"Användare:    {target.FName} {target.LName} ({target.SSN})");
        Console.WriteLine($"Roll:         {FormatRole(role.Value)}");
        Console.WriteLine($"Daglig gräns: {FormatDailyLimit(dailyLimit)}");
        Console.WriteLine($"Admin:        {admin.FName} {admin.LName}\n");

        if (!ConsoleHelper.Confirm("Lägg till användaren?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.AdminGrantAccess(account.Id, admin.Id, target.Id, role.Value, dailyLimit);
            ConsoleHelper.Pause($"\n{target.FName} {target.LName} har lagts till på kontot som {FormatRole(role.Value)}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte lägga till användare: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void RemoveUser(Admin admin, Account account, List<AccountPermission> permissions)
    {
        List<AccountPermission> removable = permissions
            .Where(p => p.CustomerId != account.PrimaryOwnerId)
            .ToList();

        if (removable.Count == 0)
        {
            ConsoleHelper.Pause("Det finns inga andra användare att ta bort från kontot.");
            return;
        }

        ConsoleHelper.PrintHeader($"Ta bort användare — {account.AccountNumber}");
        AccountPermission? selected = SelectPermission("Välj användare att ta bort:", removable);
        if (selected is null)
            return;

        string targetLabel = GetCustomerLabel(selected.CustomerId);
        if (!ConsoleHelper.Confirm($"\nTa bort {targetLabel} från kontot?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.AdminRevokeAccess(account.Id, admin.Id, selected.CustomerId);
            ConsoleHelper.Pause($"\n{targetLabel} har tagits bort från kontot.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte ta bort användare: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void ChangeUserRole(Admin admin, Account account, List<AccountPermission> permissions)
    {
        List<AccountPermission> editable = permissions
            .Where(p => p.CustomerId != account.PrimaryOwnerId)
            .ToList();

        if (editable.Count == 0)
        {
            ConsoleHelper.Pause("Det finns inga andra användare vars roll kan ändras.");
            return;
        }

        ConsoleHelper.PrintHeader($"Ändra roll — {account.AccountNumber}");
        AccountPermission? selected = SelectPermission("Välj användare:", editable);
        if (selected is null)
            return;

        Role? newRole = SelectAssignableRole();
        if (newRole is null)
            return;

        string targetLabel = GetCustomerLabel(selected.CustomerId);
        if (!ConsoleHelper.Confirm($"\nÄndra roll för {targetLabel} från {FormatRole(selected.RoleId)} till {FormatRole(newRole.Value)}?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.AdminUpdateRole(account.Id, admin.Id, selected.CustomerId, newRole.Value);
            ConsoleHelper.Pause($"\nRollen har uppdaterats till {FormatRole(newRole.Value)}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte ändra roll: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void SetOrUpdateDailyLimit(Admin admin, Account account, List<AccountPermission> permissions)
    {
        ConsoleHelper.PrintHeader($"Sätt / uppdatera daglig gräns — {account.AccountNumber}");
        AccountPermission? selected = SelectPermission("Välj användare:", permissions);
        if (selected is null)
            return;

        Console.WriteLine($"\nNuvarande daglig gräns: {FormatDailyLimit(selected.DailyLimit)}");
        decimal? newLimit = ConsoleHelper.ReadPositiveDecimal("Ny daglig gräns i kr (0 för att avbryta): ");
        if (newLimit is null)
            return;

        string targetLabel = GetCustomerLabel(selected.CustomerId);
        if (!ConsoleHelper.Confirm($"\nSätt daglig gräns för {targetLabel} till {newLimit.Value:N2} kr?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.AdminUpdateDailyLimit(account.Id, admin.Id, selected.CustomerId, newLimit.Value);
            ConsoleHelper.Pause($"\nDaglig gräns uppdaterad till {newLimit.Value:N2} kr.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte uppdatera daglig gräns: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void RemoveDailyLimit(Admin admin, Account account, List<AccountPermission> permissions)
    {
        List<AccountPermission> withLimit = permissions
            .Where(p => p.DailyLimit.HasValue)
            .ToList();

        if (withLimit.Count == 0)
        {
            ConsoleHelper.Pause("Ingen användare på kontot har en daglig gräns.");
            return;
        }

        ConsoleHelper.PrintHeader($"Ta bort daglig gräns — {account.AccountNumber}");
        AccountPermission? selected = SelectPermission("Välj användare:", withLimit);
        if (selected is null)
            return;

        string targetLabel = GetCustomerLabel(selected.CustomerId);
        if (!ConsoleHelper.Confirm($"\nTa bort den dagliga gränsen ({selected.DailyLimit!.Value:N2} kr) för {targetLabel}?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.AdminUpdateDailyLimit(account.Id, admin.Id, selected.CustomerId, null);
            ConsoleHelper.Pause($"\nDen dagliga gränsen för {targetLabel} har tagits bort.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte ta bort daglig gräns: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    // --- Hjälpmetoder för att söka konto och skriva ut listor ---

    // admin kan hitta ett konto antingen med kontonummer eller via kundens personnummer
    private Account? FindAccount(string heading)
    {
        Console.WriteLine(heading);
        Console.WriteLine("1. Sök via kontonummer");
        Console.WriteLine("2. Sök via kundens personnummer");
        Console.WriteLine("0. Tillbaka");
        Console.Write("\nVälj ett alternativ: ");

        return Console.ReadLine()?.Trim() switch
        {
            "1" => FindAccountByNumber(),
            "2" => FindAccountByCustomerSsn(),
            _ => null
        };
    }

    private Account? FindAccountByNumber()
    {
        string accountNumber = ConsoleHelper.ReadRequired("Kontonummer (t.ex. 8105-1234567): ");
        Account? account = _accountService.GetByAccountNumber(accountNumber);

        if (account is null)
            ConsoleHelper.Pause("Inget konto hittades med det kontonumret.");

        return account;
    }

    private Account? FindAccountByCustomerSsn()
    {
        string ssn = ConsoleHelper.ReadRequired("Kundens personnummer (ÅÅÅÅMMDD-XXXX): ");
        Customer? customer = _customerService.GetBySsn(ssn);

        if (customer is null)
        {
            ConsoleHelper.Pause("Ingen kund hittades med det personnumret.");
            return null;
        }

        List<Account> accounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();
        if (accounts.Count == 0)
        {
            ConsoleHelper.Pause("Kunden har inga konton.");
            return null;
        }

        return ConsoleHelper.SelectAccount($"\nKonton för {customer.FName} {customer.LName}:", accounts);
    }

    private void PrintPermissions(List<AccountPermission> permissions, int primaryOwnerId)
    {
        Console.WriteLine("Användare med behörighet:");
        if (permissions.Count == 0)
        {
            Console.WriteLine("  (Inga användare)");
            return;
        }

        foreach (AccountPermission permission in permissions)
        {
            string customerLabel = GetCustomerLabel(permission.CustomerId);
            string ownerTag = permission.CustomerId == primaryOwnerId ? " (Huvudägare)" : string.Empty;
            Console.WriteLine($"  {customerLabel}{ownerTag}  |  Roll: {FormatRole(permission.RoleId),-8}  |  Daglig gräns: {FormatDailyLimit(permission.DailyLimit)}");
        }
    }

    private AccountPermission? SelectPermission(string title, List<AccountPermission> permissions)
    {
        Console.WriteLine(title);
        for (int i = 0; i < permissions.Count; i++)
        {
            AccountPermission p = permissions[i];
            Console.WriteLine($"{i + 1}. {GetCustomerLabel(p.CustomerId)}  |  Roll: {FormatRole(p.RoleId)}  |  Daglig gräns: {FormatDailyLimit(p.DailyLimit)}");
        }

        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj användare: ");

        if (!int.TryParse(Console.ReadLine()?.Trim(), out int choice) || choice == 0)
            return null;

        if (choice < 1 || choice > permissions.Count)
        {
            ConsoleHelper.Pause("Ogiltigt val.");
            return null;
        }

        return permissions[choice - 1];
    }

    private string GetCustomerLabel(int customerId)
    {
        Customer? customer = _customerService.GetById(customerId);
        return customer is not null
            ? $"{customer.FName} {customer.LName} ({customer.SSN})"
            : $"Kund #{customerId}";
    }

    private static Role? SelectAssignableRole()
    {
        Console.WriteLine("\nVälj roll:");
        Console.WriteLine("1. Medägare");
        Console.WriteLine("2. Barn");
        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj ett alternativ: ");

        return Console.ReadLine()?.Trim() switch
        {
            "1" => Role.CoOwner,
            "2" => Role.Child,
            _ => null
        };
    }

    private static string FormatRole(Role role) => role switch
    {
        Role.Owner => "Ägare",
        Role.CoOwner => "Medägare",
        Role.Child => "Barn",
        _ => role.ToString()
    };

    private static string FormatDailyLimit(decimal? dailyLimit) =>
        dailyLimit.HasValue ? $"{dailyLimit.Value:N2} kr" : "Ingen";
}
