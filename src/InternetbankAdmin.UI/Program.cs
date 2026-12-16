namespace InternetbankAdmin.UI;

using System.Text;
using Internetbank.Core.Services;
using Internetbank.Infrastructure.Repositories;
using Internetbank.Infrastructure.Security;
using InternetbankAdmin.UI.Screens;

class Program
{
    static void Main(string[] args)
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        string connectionStringPath = Path.Combine(AppContext.BaseDirectory, "connectionString.txt");
        if (!File.Exists(connectionStringPath))
        {
            Console.WriteLine($"Kunde inte hitta anslutningssträngen på: {connectionStringPath}");
            return;
        }

        string connectionString = File.ReadAllText(connectionStringPath).Trim();
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("Anslutningssträngen i connectionString.txt är tom.");
            return;
        }

        // Infrastructure
        var passwordHasher = new PasswordHasher();
        var adminRepo = new AdminRepo(connectionString);
        var adminLoginRepo = new AdminLoginRepo(connectionString);
        var customerRepo = new CustomerRepo(connectionString);
        var accountRepo = new AccountRepo(connectionString);
        var accountPermissionRepo = new AccountPermissionRepo(connectionString);
        var transactionRepo = new TransactionRepo(connectionString);

        // Core services
        var adminService = new AdminService(adminRepo, passwordHasher);
        var adminAuthService = new AdminAuthService(adminLoginRepo, adminRepo, passwordHasher);
        var customerService = new CustomerService(customerRepo, passwordHasher);
        var accountService = new AccountService(accountRepo, customerRepo);
        var accountPermissionService = new AccountPermissionService(accountPermissionRepo, accountRepo, customerRepo, adminRepo);
        var transactionService = new TransactionService(transactionRepo, accountRepo, accountPermissionRepo, adminRepo);

        // UI screens
        var loginScreen = new LoginScreen(adminAuthService);
        var registerScreen = new RegisterAdminScreen(adminService);
        var managePermissionsScreen = new ManagePermissionsScreen(customerService, accountService, accountPermissionService);
        var manageAccountsScreen = new ManageAccountsScreen(customerService, accountService, accountPermissionService, managePermissionsScreen);
        var manageTransactionsScreen = new ManageTransactionsScreen(customerService, accountService, transactionService);
        var dashboardScreen = new AdminDashboardScreen(manageAccountsScreen, manageTransactionsScreen);
        var welcomeScreen = new WelcomeScreen(loginScreen, registerScreen, dashboardScreen);

        welcomeScreen.Show();
    }
}
