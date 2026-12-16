namespace Internetbank.Core.Interfaces;

// interface för lösenordshashning så Core inte behöver känna till BCrypt direkt
public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string hashedPassword, string providedPassword);
}