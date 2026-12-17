namespace InternetbankAdmin.UI.Screens;

using Internetbank.Core.Entities.Users;
using InternetbankAdmin.UI.Helpers;

// huvudmenyn efter att en admin har loggat in
public class AdminDashboardScreen
{
    private readonly ManageAccountsScreen _manageAccountsScreen;
    private readonly ManageTransactionsScreen _manageTransactionsScreen;

    public AdminDashboardScreen(
        ManageAccountsScreen manageAccountsScreen,
        ManageTransactionsScreen manageTransactionsScreen)
    {
        _manageAccountsScreen = manageAccountsScreen;
        _manageTransactionsScreen = manageTransactionsScreen;
    }

    public void Show(Admin admin)
    {
        while (true)
        {
            ConsoleHelper.PrintHeader($"Adminpanel — {admin.FName} {admin.LName}");

            Console.WriteLine("--- Vad vill du göra? ---");
            Console.WriteLine("1. Hantera bankkonton och behörigheter");
            Console.WriteLine("2. Hantera och visa transaktioner");
            Console.WriteLine("0. Logga ut");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    _manageAccountsScreen.Show(admin);
                    break;

                case "2":
                    _manageTransactionsScreen.Show(admin);
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Ogiltigt val. Försök igen.");
                    break;
            }
        }
    }
}
