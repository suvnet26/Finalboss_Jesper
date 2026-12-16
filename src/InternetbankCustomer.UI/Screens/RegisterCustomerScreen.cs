namespace InternetbankCustomer.UI.Screens;

using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;
using InternetbankCustomer.UI.Helpers;

// skärmen för att skapa ett nytt kundkonto (all validering och lösenordshashning sker i CustomerService)
public class RegisterCustomerScreen
{
    private readonly ICustomerService _customerService;

    public RegisterCustomerScreen(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public Customer? Show()
    {
        ConsoleHelper.PrintHeader("Skapa kundkonto");

        string fName = ConsoleHelper.ReadRequired("Förnamn: ");
        string lName = ConsoleHelper.ReadRequired("Efternamn: ");
        string ssn = ConsoleHelper.ReadRequired("Personnummer (ÅÅÅÅMMDD-XXXX): ");
        string email = ConsoleHelper.ReadRequired("E-postadress: ");
        string address = ConsoleHelper.ReadRequired("Adress: ");
        string phoneNr = ConsoleHelper.ReadRequired("Telefonnummer: ");
        string password = ConsoleHelper.ReadPassword("Lösenord: ");

        try
        {
            return _customerService.RegisterCustomer(fName, lName, ssn, email, address, phoneNr, password);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nKunde inte skapa konto: {ex.Message}");
            ConsoleHelper.Pause("Tryck på valfri tangent för att återgå...");
            return null;
        }
    }
}
