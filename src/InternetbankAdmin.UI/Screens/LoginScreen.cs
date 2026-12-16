namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankAdmin.UI.Helpers;

// skärmen för att logga in som admin
public class LoginScreen
{
    private readonly IAdminAuthService _authService;

    public LoginScreen(IAdminAuthService authService)
    {
        _authService = authService;
    }

    public Admin? Show()
    {
        ConsoleHelper.PrintHeader("Administratörsinloggning");

        string ssn = ConsoleHelper.ReadRequired("Personnummer (ÅÅÅÅMMDD-XXXX): ");
        string password = ConsoleHelper.ReadPassword("Lösenord: ");

        // fångar eventuella fel från servicen (t.ex. om kontot är låst) så programmet inte kraschar
        try
        {
            Admin? admin = _authService.Login(ssn, password);

            if (admin is null)
            {
                ConsoleHelper.Pause("Felaktigt personnummer eller lösenord. Tryck på valfri tangent för att fortsätta...");
                return null;
            }

            Console.WriteLine($"\nDu har loggat in som administratör, {admin.FName}!");
            ConsoleHelper.Pause("Tryck på valfri tangent för att gå vidare till adminpanelen...");
            return admin;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nInloggningen misslyckades: {ex.Message}");
            ConsoleHelper.Pause();
            return null;
        }
    }
}
