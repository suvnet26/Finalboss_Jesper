namespace Internetbank.Infrastructure.Security;
using Internetbank.Core.Interfaces;
using BC = BCrypt.Net.BCrypt;

// sköter hashning och kontroll av lösenord med BCrypt så vi aldrig sparar riktiga lösenord i databasen
public class PasswordHasher : IPasswordHasher
{
    // styr hur tungt/långsamt det är att hasha, högre siffra = säkrare mot brute force
    private const int WorkFactor = 12;

    // gör om lösenordet till en hash (BCrypt lägger automatiskt till ett unikt salt varje gång)
    public string HashPassword(string password)
    {
        return BC.HashPassword(password, WorkFactor);
    }

    // kollar om lösenordet som användaren skrev in matchar hashen från databasen
    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        return BC.Verify(providedPassword, hashedPassword);
    }
}