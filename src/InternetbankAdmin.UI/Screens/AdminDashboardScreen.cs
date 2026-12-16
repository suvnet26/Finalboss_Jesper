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
            Console.WriteLine("1. Hantera kunder");
            Console.WriteLine("2. Hantera bankkonton och behörigheter");
            Console.WriteLine("3. Hantera och visa transaktioner");
            Console.WriteLine("4. Hantera inloggningar (aktivera / lås upp)");
            Console.WriteLine("5. Hantera administratörer");
            Console.WriteLine("6. Egna kontoinställningar och lösenord");
            Console.WriteLine("0. Logga ut");
            Console.Write("\nVälj ett alternativ: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "2":
                    _manageAccountsScreen.Show(admin);
                    break;

                case "3":
                    _manageTransactionsScreen.Show(admin);
                    break;

                case "0":
                    return;

                default:
                    ConsoleHelper.Pause("Funktionen är inte implementerad än. Tryck på valfri tangent...");
                    break;
            }
        }
    }
}
