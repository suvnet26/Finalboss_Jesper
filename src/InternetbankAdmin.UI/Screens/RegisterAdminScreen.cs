namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankAdmin.UI.Helpers;

// skärmen för att registrera en ny administratör
public class RegisterAdminScreen
{
    private readonly IAdminService _adminService;

    public RegisterAdminScreen(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public Admin? Show()
    {
        ConsoleHelper.PrintHeader("Skapa administratörskonto");

        string fName = ConsoleHelper.ReadRequired("Förnamn: ");
        string lName = ConsoleHelper.ReadRequired("Efternamn: ");
        string ssn = ConsoleHelper.ReadRequired("Personnummer (ÅÅÅÅMMDD-XXXX): ");
        string email = ConsoleHelper.ReadRequired("E-postadress: ");
        string address = ConsoleHelper.ReadRequired("Adress: ");
        string password = ConsoleHelper.ReadPassword("Lösenord: ");

        try
        {
            return _adminService.RegisterAdmin(fName, lName, ssn, email, address, password);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte skapa administratörskonto: {ex.Message}");
            ConsoleHelper.Pause("Tryck på valfri tangent för att återgå...");
            return null;
        }
    }
}
