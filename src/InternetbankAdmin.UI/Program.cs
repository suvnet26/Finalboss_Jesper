namespace InternetbankAdmin.UI;

using System.Text;
using Internetbank.Core.Services;
using Internetbank.Infrastructure.Repositories;
using Internetbank.Infrastructure.Security;
using InternetbankAdmin.UI.Screens;

// startpunkten för admin-programmet, här kopplar vi ihop hela projektet (repos -> services -> skärmar)
class Program
{
    static void Main(string[] args)
    {
        // sätter UTF-8 så å, ä och ö funkar ordentligt i konsolen
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        // läser in anslutningssträngen till databasen från textfilen istället för att hårdkoda lösenordet i koden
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

        // skapar allt i Infrastructure-lagret (databas-repos och lösenordshashare)
        var passwordHasher = new PasswordHasher();
        var adminRepo = new AdminRepo(connectionString);
        var adminLoginRepo = new AdminLoginRepo(connectionString);
        var customerRepo = new CustomerRepo(connectionString);
        var accountRepo = new AccountRepo(connectionString);
        var accountPermissionRepo = new AccountPermissionRepo(connectionString);
        var transactionRepo = new TransactionRepo(connectionString);

        // skapar alla services i Core och skickar in repos (manuell dependency injection)
        var adminService = new AdminService(adminRepo, passwordHasher);
        var adminAuthService = new AdminAuthService(adminLoginRepo, adminRepo, passwordHasher);
        var customerService = new CustomerService(customerRepo, passwordHasher);
        var accountService = new AccountService(accountRepo, customerRepo);
        var accountPermissionService = new AccountPermissionService(accountPermissionRepo, accountRepo, customerRepo, adminRepo);
        var transactionService = new TransactionService(transactionRepo, accountRepo, accountPermissionRepo, adminRepo);

        // skapar alla UI-skärmar och kopplar ihop menyerna
        var loginScreen = new LoginScreen(adminAuthService);
        var registerScreen = new RegisterAdminScreen(adminService);
        var managePermissionsScreen = new ManagePermissionsScreen(customerService, accountService, accountPermissionService);
        var manageAccountsScreen = new ManageAccountsScreen(customerService, accountService, accountPermissionService, managePermissionsScreen);
        var manageTransactionsScreen = new ManageTransactionsScreen(customerService, accountService, transactionService);
        var dashboardScreen = new AdminDashboardScreen(manageAccountsScreen, manageTransactionsScreen);
        var welcomeScreen = new WelcomeScreen(loginScreen, registerScreen, dashboardScreen);

        // startar huvudmenyn
        welcomeScreen.Show();
    }
}
