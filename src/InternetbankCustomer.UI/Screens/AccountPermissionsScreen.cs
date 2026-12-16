namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Enums;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

// här hanterar kunder behörigheter på sina konton (olika menyer beroende på om man är Ägare, Medägare eller Barn)
public class AccountPermissionsScreen
{
    private readonly IAccountService _accountService;
    private readonly IAccountPermissionService _accountPermissionService;
    private readonly ICustomerService _customerService;

    public AccountPermissionsScreen(
        IAccountService accountService,
        IAccountPermissionService accountPermissionService,
        ICustomerService customerService)
    {
        _accountService = accountService;
        _accountPermissionService = accountPermissionService;
        _customerService = customerService;
    }

    public void Show(Customer customer)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Hantera kontobehörigheter");

            List<Account> myAccounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();
            if (myAccounts.Count == 0)
            {
                ConsoleHelper.Pause("Du har inga konton än.");
                return;
            }

            Account? selectedAccount = SelectAccountWithRole(myAccounts, customer.Id);
            if (selectedAccount is null)
                return;

            ManageAccountPermissions(customer, selectedAccount);
        }
    }

    private void ManageAccountPermissions(Customer customer, Account account)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader($"Behörigheter — [{account.AccountType}] {account.AccountNumber}");

            List<AccountPermission> permissions = _accountPermissionService
                .GetPermissionsForAccount(account.Id)
                .ToList();

            PrintPermissions(permissions, account.PrimaryOwnerId);

            AccountPermission? myPermission = permissions.FirstOrDefault(p => p.CustomerId == customer.Id);
            if (myPermission is null)
            {
                ConsoleHelper.Pause("Du saknar behörighet för detta konto.");
                return;
            }

            // medägare får bara en mindre meny där dom kan ändra sin egen dagliga gräns
            if (myPermission.RoleId == Role.CoOwner)
            {
                if (!HandleCoOwnerMenu(customer, account, myPermission))
                    return;

                continue;
            }

            // barn (och andra som inte är ägare) får bara titta men inte ändra nåt
            if (myPermission.RoleId != Role.Owner)
            {
                Console.WriteLine("\nDu kan inte ändra behörigheter eller daglig gräns för detta konto.");
                ConsoleHelper.Pause();
                return;
            }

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
                    AddUser(customer, account);
                    break;

                case "2":
                    RemoveUser(customer, account, permissions);
                    break;

                case "3":
                    ChangeUserRole(customer, account, permissions);
                    break;

                case "4":
                    SetOrUpdateDailyLimit(customer, account, permissions);
                    break;

                case "5":
                    RemoveDailyLimit(customer, account, permissions);
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val.");
                    break;
            }
        }
    }

    private bool HandleCoOwnerMenu(Customer customer, Account account, AccountPermission myPermission)
    {
        Console.WriteLine("\nSom medägare kan du hantera din egen dagliga gräns.");
        Console.WriteLine("\n--- Vad vill du göra? ---");
        Console.WriteLine("1. Sätt / uppdatera min dagliga gräns");
        Console.WriteLine("2. Ta bort min dagliga gräns");
        Console.WriteLine("0. Tillbaka");
        Console.Write("\nVälj ett alternativ: ");

        switch (Console.ReadLine()?.Trim())
        {
            case "1":
                SetOrUpdateOwnDailyLimit(customer, account, myPermission);
                return true;

            case "2":
                RemoveOwnDailyLimit(customer, account, myPermission);
                return true;

            case "0":
                return false;

            default:
                ConsoleHelper.Pause("Ogiltigt val.");
                return true;
        }
    }

    private void SetOrUpdateOwnDailyLimit(Customer actingCustomer, Account account, AccountPermission myPermission)
    {
        ConsoleHelper.PrintHeader($"Min dagliga gräns — {account.AccountNumber}");
        Console.WriteLine($"Nuvarande daglig gräns: {FormatDailyLimit(myPermission.DailyLimit)}\n");

        decimal? newLimit = ConsoleHelper.ReadPositiveDecimal("Ny daglig gräns i kr (0 för att avbryta): ");
        if (newLimit is null)
            return;

        if (!ConsoleHelper.Confirm($"\nSätt din dagliga gräns till {newLimit.Value:N2} kr?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.UpdateDailyLimit(account.Id, actingCustomer.Id, actingCustomer.Id, newLimit.Value);
            ConsoleHelper.Pause($"\nDin dagliga gräns har uppdaterats till {newLimit.Value:N2} kr.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte uppdatera daglig gräns: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void RemoveOwnDailyLimit(Customer actingCustomer, Account account, AccountPermission myPermission)
    {
        if (!myPermission.DailyLimit.HasValue)
        {
            ConsoleHelper.Pause("Du har ingen daglig gräns inställd på detta konto.");
            return;
        }

        ConsoleHelper.PrintHeader($"Ta bort min dagliga gräns — {account.AccountNumber}");

        if (!ConsoleHelper.Confirm($"Ta bort din dagliga gräns ({myPermission.DailyLimit.Value:N2} kr)?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.UpdateDailyLimit(account.Id, actingCustomer.Id, actingCustomer.Id, null);
            ConsoleHelper.Pause("\nDin dagliga gräns har tagits bort.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte ta bort daglig gräns: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void AddUser(Customer actingCustomer, Account account)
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
        Console.WriteLine($"Daglig gräns: {FormatDailyLimit(dailyLimit)}\n");

        if (!ConsoleHelper.Confirm("Lägg till användaren?"))
        {
            ConsoleHelper.Pause("Åtgärden avbröts.");
            return;
        }

        try
        {
            _accountPermissionService.GrantAccess(account.Id, actingCustomer.Id, target.Id, role.Value, dailyLimit);
            ConsoleHelper.Pause($"\n{target.FName} {target.LName} har lagts till på kontot som {FormatRole(role.Value)}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte lägga till användare: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void RemoveUser(Customer actingCustomer, Account account, List<AccountPermission> permissions)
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
            _accountPermissionService.RevokeAccess(account.Id, actingCustomer.Id, selected.CustomerId);
            ConsoleHelper.Pause($"\n{targetLabel} har tagits bort från kontot.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte ta bort användare: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void ChangeUserRole(Customer actingCustomer, Account account, List<AccountPermission> permissions)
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
            _accountPermissionService.UpdateRole(account.Id, actingCustomer.Id, selected.CustomerId, newRole.Value);
            ConsoleHelper.Pause($"\nRollen har uppdaterats till {FormatRole(newRole.Value)}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte ändra roll: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void SetOrUpdateDailyLimit(Customer actingCustomer, Account account, List<AccountPermission> permissions)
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
            _accountPermissionService.UpdateDailyLimit(account.Id, actingCustomer.Id, selected.CustomerId, newLimit.Value);
            ConsoleHelper.Pause($"\nDaglig gräns uppdaterad till {newLimit.Value:N2} kr.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte uppdatera daglig gräns: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void RemoveDailyLimit(Customer actingCustomer, Account account, List<AccountPermission> permissions)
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
            _accountPermissionService.UpdateDailyLimit(account.Id, actingCustomer.Id, selected.CustomerId, null);
            ConsoleHelper.Pause($"\nDen dagliga gränsen för {targetLabel} har tagits bort.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte ta bort daglig gräns: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    // --- Hjälpmetoder för utskrift och val i menyn ---

    private Account? SelectAccountWithRole(List<Account> accounts, int customerId)
    {
        Console.WriteLine("Välj konto att hantera:");
        for (int i = 0; i < accounts.Count; i++)
        {
            Account account = accounts[i];
            AccountPermission? perm = _accountPermissionService.GetPermission(account.Id, customerId);
            string roleText = perm is not null ? FormatRole(perm.RoleId) : "-";
            string limitText = perm?.DailyLimit is not null ? $"  |  Daglig gräns: {perm.DailyLimit.Value:N2} kr" : string.Empty;

            Console.WriteLine($"{i + 1}. [{account.AccountType}] {account.AccountNumber}  |  Roll: {roleText}{limitText}");
        }

        Console.WriteLine("0. Tillbaka");
        Console.Write("\nVälj konto: ");

        if (!int.TryParse(Console.ReadLine()?.Trim(), out int choice) || choice == 0)
            return null;

        if (choice < 1 || choice > accounts.Count)
        {
            ConsoleHelper.Pause("Ogiltigt val.");
            return null;
        }

        return accounts[choice - 1];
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
