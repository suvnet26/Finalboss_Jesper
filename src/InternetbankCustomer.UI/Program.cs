namespace InternetbankCustomer.UI;

using System.Text;
using Internetbank.Core.Services;
using Internetbank.Infrastructure.Repositories;
using Internetbank.Infrastructure.Security;
using InternetbankCustomer.UI.Screens;

// startpunkten för kund-appen, här skapar vi och kopplar ihop alla delar av programmet
class Program
{
    static void Main(string[] args)
    {
        // fixar UTF-8 så svenska bokstäver (åäö) funkar både att skriva in och visa i konsolen
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        // läser databasens connection string från filen connectionString.txt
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

        // skapar allt som pratar med databasen och lösenordshashning (Infrastructure)
        var passwordHasher = new PasswordHasher();
        var customerRepo = new CustomerRepo(connectionString);
        var customerLoginRepo = new CustomerLoginRepo(connectionString);
        var accountRepo = new AccountRepo(connectionString);
        var accountPermissionRepo = new AccountPermissionRepo(connectionString);
        var transactionRepo = new TransactionRepo(connectionString);
        var adminRepo = new AdminRepo(connectionString);

        // skapar alla services med affärslogiken och skickar in repos (manuell dependency injection)
        var customerService = new CustomerService(customerRepo, passwordHasher);
        var customerAuthService = new CustomerAuthService(customerLoginRepo, customerRepo, passwordHasher);
        var accountService = new AccountService(accountRepo, customerRepo);
        var accountPermissionService = new AccountPermissionService(accountPermissionRepo, accountRepo, customerRepo, adminRepo);
        var transactionService = new TransactionService(transactionRepo, accountRepo, accountPermissionRepo, adminRepo);

        // skapar alla skärmar i UI:t och kopplar in vilka services och underskärmar dom behöver
        var loginScreen = new LoginScreen(customerAuthService);
        var registerScreen = new RegisterCustomerScreen(customerService);
        var openAccountScreen = new OpenAccountScreen(accountService);
        var transferScreen = new TransferScreen(accountService, transactionService);
        var depositWithdrawScreen = new DepositWithdrawScreen(accountService, transactionService);
        var transactionHistoryScreen = new TransactionHistoryScreen(accountService, transactionService);
        var accountPermissionsScreen = new AccountPermissionsScreen(accountService, accountPermissionService, customerService);
        var dashboardScreen = new CustomerDashboardScreen(
            accountService,
            openAccountScreen,
            transferScreen,
            depositWithdrawScreen,
            transactionHistoryScreen,
            accountPermissionsScreen);
        var welcomeScreen = new WelcomeScreen(loginScreen, registerScreen, dashboardScreen);

        // drar igång startskärmen
        welcomeScreen.Show();
    }
}
