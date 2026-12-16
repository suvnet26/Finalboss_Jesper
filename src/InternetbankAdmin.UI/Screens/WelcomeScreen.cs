namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Users;
using InternetbankAdmin.UI.Helpers;

// första menyn man ser i admin-appen (logga in, skapa ny admin eller avsluta)
public class WelcomeScreen
{
    private readonly LoginScreen _loginScreen;
    private readonly RegisterAdminScreen _registerScreen;
    private readonly AdminDashboardScreen _dashboardScreen;

    public WelcomeScreen(
        LoginScreen loginScreen,
        RegisterAdminScreen registerScreen,
        AdminDashboardScreen dashboardScreen)
    {
        _loginScreen = loginScreen;
        _registerScreen = registerScreen;
        _dashboardScreen = dashboardScreen;
    }

    public void Show()
    {
        while (true)
        {
            ConsoleHelper.PrintHeader("Internetbanken — Administration");
            Console.WriteLine("1. Logga in");
            Console.WriteLine("2. Skapa ett nytt administratörskonto");
            Console.WriteLine("0. Avsluta");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    Admin? loggedInAdmin = _loginScreen.Show();
                    if (loggedInAdmin is not null)
                    {
                        _dashboardScreen.Show(loggedInAdmin);
                    }
                    break;

                case "2":
                    Admin? newAdmin = _registerScreen.Show();
                    if (newAdmin is not null)
                    {
                        Console.WriteLine($"\nAdministratörskonto skapat för {newAdmin.FName} {newAdmin.LName}! Du kan nu logga in.");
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
