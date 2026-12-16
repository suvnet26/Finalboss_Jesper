namespace Internetbank.Tests;
using Internetbank.Infrastructure.Security;

// enhetstester (xUnit) som kollar att vår BCrypt-lösenordshashning funkar som den ska
public class PasswordHasherTest
{
    private readonly PasswordHasher _Hasher = new PasswordHasher();

    // testar att lösenordet faktiskt blir hashat och inte sparas i klartext
    [Fact]
    public void HashPassword_ShouldReturnHashedStringNotPlainText()
    {
        // Arrange (förbered testdata)
        string password = "TestLösen123";
        // Act (kör metoden vi vill testa)
        string hash = _Hasher.HashPassword(password);
        // Assert (kolla att resultatet stämmer)
        Assert.False(string.IsNullOrEmpty(hash));
        Assert.NotEqual(password, hash);
    }


    // testar att rätt lösenord blir godkänt mot hashen
    [Fact]
    public void VerifyPassword_ShouldReturnTrueForCorrectPassword()
    {
        // Arrange
        string password = "TestPassword123";
        string hash = _Hasher.HashPassword(password);
        // Act
        bool result = _Hasher.VerifyPassword(hash, password);
        // Assert
        Assert.True(result);
    }

    // testar att fel lösenord inte blir godkänt
    [Fact]
    public void VerifyPassword_ShouldReturnFalseIfIncorrectPassword()
    {
        // Arrange
        string password = "TestLösen123";
        string hash = _Hasher.HashPassword(password);
        string incorrectPassword = "FelLösen123";
        // Act
        bool isVerified = _Hasher.VerifyPassword(hash, incorrectPassword);
        // Assert
        Assert.False(isVerified);
    }

    // testar att samma lösenord får olika hashar varje gång (tack vare random salt) men båda funkar att logga in med
    [Fact]
    public void HashPassword_SamePasswordShouldGenerateDifferentHashes()
    {
        // Arrange
        string password = "TestLösen123";
        // Act
        string hash1 = _Hasher.HashPassword(password);
        string hash2 = _Hasher.HashPassword(password);
        // Assert
        Assert.NotEqual(hash1, hash2);
        Assert.True(_Hasher.VerifyPassword(hash1, password));
        Assert.True(_Hasher.VerifyPassword(hash2, password));
    }
}
