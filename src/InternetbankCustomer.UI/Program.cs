namespace InternetbankCustomer.UI;

using System.Text;
using Internetbank.Core.Services;
using Internetbank.Infrastructure.Repositories;
using Internetbank.Infrastructure.Security;
using InternetbankCustomer.UI.Screens;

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
        var customerRepo = new CustomerRepo(connectionString);
        var customerLoginRepo = new CustomerLoginRepo(connectionString);
        var accountRepo = new AccountRepo(connectionString);

        // Core services
        var customerService = new CustomerService(customerRepo, passwordHasher);
        var customerAuthService = new CustomerAuthService(customerLoginRepo, customerRepo, passwordHasher);
        var accountService = new AccountService(accountRepo, customerRepo);

        // UI screens
        var loginScreen = new LoginScreen(customerAuthService);
        var registerScreen = new RegisterCustomerScreen(customerService);
        var openAccountScreen = new OpenAccountScreen(accountService);
        var dashboardScreen = new CustomerDashboardScreen(accountService, openAccountScreen);
        var welcomeScreen = new WelcomeScreen(loginScreen, registerScreen, dashboardScreen);

        welcomeScreen.Show();
    }
}
