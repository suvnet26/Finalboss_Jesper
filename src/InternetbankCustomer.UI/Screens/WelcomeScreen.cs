namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Users;
using InternetbankCustomer.UI.Helpers;

// startskärmen för kunder där man väljer att logga in eller registrera sig
public class WelcomeScreen
{
    private readonly LoginScreen _loginScreen;
    private readonly RegisterCustomerScreen _registerScreen;
    private readonly CustomerDashboardScreen _dashboardScreen;

    public WelcomeScreen(
        LoginScreen loginScreen,
        RegisterCustomerScreen registerScreen,
        CustomerDashboardScreen dashboardScreen)
    {
        _loginScreen = loginScreen;
        _registerScreen = registerScreen;
        _dashboardScreen = dashboardScreen;
    }

    public void Show()
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Välkommen till Internetbanken");
            Console.WriteLine("1. Logga in");
            Console.WriteLine("2. Skapa ett nytt kundkonto");
            Console.WriteLine("0. Avsluta");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    Customer? loggedInCustomer = _loginScreen.Show();
                    if (loggedInCustomer is not null)
                    {
                        _dashboardScreen.Show(loggedInCustomer);
                    }
                    break;

                case "2":
                    Customer? newCustomer = _registerScreen.Show();
                    if (newCustomer is not null)
                    {
                        Console.WriteLine($"\nKonto skapat för {newCustomer.FName} {newCustomer.LName}! Du kan nu logga in.");
                        ConsoleHelper.Pause();
                    }
                    break;

                case "0":
                    Console.WriteLine("\nHej då!");
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val. Tryck på valfri tangent för att försöka igen...");
                    break;
            }
        }
    }
}
