namespace Internetbank.Tests;
using Internetbank.Infrastructure.Security;

public class PasswordHasherTest
{
    private readonly PasswordHasher _Hasher = new PasswordHasher();
    [Fact]
    public void HashPassword_ShouldReturnHashedStringNotPlainText()
    {
        //Arrange
        string password = "TestLösen123";
        //Act
        string hash = _Hasher.HashPassword(password);
        //Assert
        Assert.False(string.IsNullOrEmpty(hash));
        Assert.NotEqual(password, hash);
    }


    [Fact]
    public void VerifyPassword_ShouldReturnTrueForCorrectPassword()
    {
        //Arrange
        string password = "TestPassword123";
        string hash = _Hasher.HashPassword(password);
        //Act
        bool result = _Hasher.VerifyPassword(hash, password);
        //Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalseIfIncorrectPassword()
    {
        //Arrange
        string password = "TestLösen123";
        string hash = _Hasher.HashPassword(password);
        string incorrectPassword = "FelLösen123";
        //Act
        bool isVerified = _Hasher.VerifyPassword(hash, incorrectPassword);
        //Assert
        Assert.False(isVerified);
    }

    [Fact]
    public void HashPassword_SamePasswordShouldGenerateDifferentHashes()
    {
        //Arrange
        string password = "TestLösen123";
        //Act
        string hash1 = _Hasher.HashPassword(password);
        string hash2 = _Hasher.HashPassword(password);
        //Assert
        Assert.NotEqual(hash1, hash2);
        Assert.True(_Hasher.VerifyPassword(hash1, password));
        Assert.True(_Hasher.VerifyPassword(hash2, password));
    }
}
