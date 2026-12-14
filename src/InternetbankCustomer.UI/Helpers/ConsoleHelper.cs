namespace InternetbankCustomer.UI.Helpers;

using System.Text;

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
            {
                return input;
            }

            Console.WriteLine("Detta fält får inte vara tomt. Försök igen.");
        }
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
            {
                return password.ToString();
            }

            Console.WriteLine("Lösenordet får inte vara tomt. Försök igen.");
        }
    }

    public static void Pause(string message = "Tryck på valfri tangent för att fortsätta...")
    {
        Console.WriteLine($"\n{message}");
        Console.ReadKey(intercept: true);
    }
}
