namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

// inloggningsskärmen för kunder
public class LoginScreen
{
    private readonly ICustomerAuthService _authService;

    public LoginScreen(ICustomerAuthService authService)
    {
        _authService = authService;
    }

    public Customer? Show()
    {
        ConsoleHelper.PrintHeader("Kundinloggning");

        string ssn = ConsoleHelper.ReadRequired("Personnummer (ÅÅÅÅMMDD-XXXX): ");
        string password = ConsoleHelper.ReadPassword("Lösenord: ");

        // använder try/catch så t.ex. låst konto visas som ett snyggt meddelande istället för krasch
        try
        {
            Customer? customer = _authService.Login(ssn, password);

            if (customer is null)
            {
                ConsoleHelper.Pause("Felaktigt personnummer eller lösenord. Tryck på valfri tangent för att fortsätta...");
                return null;
            }

            Console.WriteLine($"\nDu har loggat in, {customer.FName}!");
            ConsoleHelper.Pause("Tryck på valfri tangent för att gå vidare till din översikt...");
            return customer;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nInloggningen misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
            return null;
        }
    }
}
