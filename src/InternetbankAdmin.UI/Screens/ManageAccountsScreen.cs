namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Enums;
using Internetbank.Core.Interfaces;
using InternetbankAdmin.UI.Helpers;

// här kan en admin skapa bankkonton åt kunder, se en kunds konton och gå vidare till behörigheter
public class ManageAccountsScreen
{
    private readonly ICustomerService _customerService;
    private readonly IAccountService _accountService;
    private readonly IAccountPermissionService _accountPermissionService;
    private readonly ManagePermissionsScreen _managePermissionsScreen;

    public ManageAccountsScreen(
        ICustomerService customerService,
        IAccountService accountService,
        IAccountPermissionService accountPermissionService,
        ManagePermissionsScreen managePermissionsScreen)
    {
        _customerService = customerService;
        _accountService = accountService;
        _accountPermissionService = accountPermissionService;
        _managePermissionsScreen = managePermissionsScreen;
    }

    public void Show(Admin admin)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Hantera bankkonton och behörigheter");
            Console.WriteLine("1. Skapa bankkonto åt en kund");
            Console.WriteLine("2. Visa alla bankkonton för en kund");
            Console.WriteLine("3. Hantera kontobehörigheter och dagliga gränser");
            Console.WriteLine("0. Tillbaka");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    CreateAccountForCustomer();
                    break;

                case "2":
                    ViewCustomerAccounts();
                    break;

                case "3":
                    _managePermissionsScreen.Show(admin);
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val. Tryck på valfri tangent...");
                    break;
            }
        }
    }

    private void CreateAccountForCustomer()
    {
        ConsoleHelper.PrintHeader("Skapa bankkonto åt kund");

        string ssn = ConsoleHelper.ReadRequired("Kundens personnummer (ÅÅÅÅMMDD-XXXX): ");
        Customer? customer = _customerService.GetBySsn(ssn);

        if (customer is null)
        {
            ConsoleHelper.Pause("Ingen kund hittades med det personnumret.");
            return;
        }

        Console.WriteLine($"\nVald kund: {customer.FName} {customer.LName} ({customer.SSN})");
        Console.WriteLine("\nVälj kontotyp:");
        Console.WriteLine("1. Lönekonto");
        Console.WriteLine("2. Sparkonto");
        Console.WriteLine("3. Ungdomskonto");
        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj ett alternativ: ");

        string? accountType = Console.ReadLine()?.Trim() switch
        {
            "1" => "Lönekonto",
            "2" => "Sparkonto",
            "3" => "Ungdomskonto",
            "0" => null,
            _ => string.Empty
        };

        if (accountType is null)
            return;

        if (accountType == string.Empty)
        {
            ConsoleHelper.Pause("Ogiltigt val. Tryck på valfri tangent...");
            return;
        }

        try
        {
            Account newAccount = _accountService.OpenAccount(customer.Id, accountType);
            Console.WriteLine($"\nNytt {newAccount.AccountType} skapat åt {customer.FName} {customer.LName}!");
            Console.WriteLine($"Kontonummer: {newAccount.AccountNumber}");
            ConsoleHelper.Pause();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte öppna konto: {ex.Message}");
            ConsoleHelper.Pause();
        }
    }

    private void ViewCustomerAccounts()
    {
        ConsoleHelper.PrintHeader("Visa kunds bankkonton");

        string ssn = ConsoleHelper.ReadRequired("Kundens personnummer (ÅÅÅÅMMDD-XXXX): ");
        Customer? customer = _customerService.GetBySsn(ssn);

        if (customer is null)
        {
            ConsoleHelper.Pause("Ingen kund hittades med det personnumret.");
            return;
        }

        Console.WriteLine($"\nKonton för {customer.FName} {customer.LName}:");
        List<Account> accounts = _accountService.GetAccessibleAccounts(customer.Id).ToList();

        if (accounts.Count == 0)
        {
            Console.WriteLine("  (Inga bankkonton än)");
        }
        else
        {
            foreach (Account account in accounts)
            {
                AccountPermission? perm = _accountPermissionService.GetPermission(account.Id, customer.Id);
                string roleText = perm?.RoleId switch
                {
                    Role.Owner => "Ägare",
                    Role.CoOwner => "Medägare",
                    Role.Child => "Barn",
                    _ => "-"
                };
                string limitText = perm?.DailyLimit is not null ? $"  |  Daglig gräns: {perm.DailyLimit.Value:N2} kr" : string.Empty;

                Console.WriteLine($"  [{account.AccountType}] {account.AccountNumber}  |  Saldo: {account.Balance:N2} kr  |  Roll: {roleText}{limitText}");
            }
        }

        ConsoleHelper.Pause();
    }
}
