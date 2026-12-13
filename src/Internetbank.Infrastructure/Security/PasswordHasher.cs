namespace Internetbank.Infrastructure.Security;
using Internetbank.Core.Interfaces;
using BC = BCrypt.Net.BCrypt;

public class PasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;
    public string HashPassword(string password)
    {
        return BC.HashPassword(password, WorkFactor);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        return BC.Verify(providedPassword, hashedPassword);
    }
}