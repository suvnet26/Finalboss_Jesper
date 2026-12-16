namespace InternetbankCustomer.UI.Helpers;

using System.Globalization;
using System.Text;
using Internetbank.Core.Entities.Accounts;

public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine($"=== {title} ===\n");
    }

    public static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(input))
                return input;

            Console.WriteLine("Detta fält får inte vara tomt. Försök igen.");
        }
    }

    public static string? ReadOptional(string prompt)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine()?.Trim();
        return string.IsNullOrWhiteSpace(input) ? null : input;
    }

    public static decimal? ReadPositiveDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrWhiteSpace(input) || input == "0")
                return null;

            // Accept both comma (150,50) and dot (150.50), and ignore spaces (1 000)
            string normalized = input.Replace(" ", string.Empty).Replace(',', '.');

            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value)
                && value > 0
                && decimal.Round(value, 2) == value)
            {
                return value;
            }

            Console.WriteLine("Ogiltigt belopp. Ange ett positivt tal med högst två decimaler (eller 0 för att avbryta).");
        }
    }

    public static bool Confirm(string prompt)
    {
        Console.Write($"{prompt} (j/n): ");
        string? input = Console.ReadLine()?.Trim().ToLowerInvariant();
        return input is "j" or "ja" or "y" or "yes";
    }

    public static Account? SelectAccount(string title, List<Account> accounts)
    {
        Console.WriteLine(title);
        for (int i = 0; i < accounts.Count; i++)
        {
            Account account = accounts[i];
            Console.WriteLine($"{i + 1}. [{account.AccountType}] {account.AccountNumber}  |  Saldo: {account.Balance:N2} kr");
        }

        Console.WriteLine("0. Avbryt");
        Console.Write("\nVälj konto: ");

        if (!int.TryParse(Console.ReadLine()?.Trim(), out int choice) || choice == 0)
            return null;

        if (choice < 1 || choice > accounts.Count)
        {
            Pause("Ogiltigt val.");
            return null;
        }

        return accounts[choice - 1];
    }

    public static string ReadPassword(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var password = new StringBuilder();
            ConsoleKeyInfo key;

            while ((key = Console.ReadKey(intercept: true)).Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Length--;
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            }

            Console.WriteLine();

            if (password.Length > 0)
                return password.ToString();

            Console.WriteLine("Lösenordet får inte vara tomt. Försök igen.");
        }
    }

    public static void Pause(string message = "Tryck på valfri tangent för att fortsätta...")
    {
        Console.WriteLine($"\n{message}");
        Console.ReadKey(intercept: true);
    }
}
