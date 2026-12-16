namespace Internetbank.Core.Entities.Accounts;

public class Account
{
    public int Id { get; private set; }
    public string AccountNumber { get; private set; }
    public string AccountType { get; private set; }
    public decimal Balance { get; private set; }
    public DateTime CreationDate { get; private set; }
    public int PrimaryOwnerId { get; private set; }

    private Account()
    {
        AccountNumber = string.Empty;
        AccountType = string.Empty;
    }

    public Account(int id, string accountNumber, string accountType, decimal balance, DateTime creationDate, int primaryOwnerId)
    {
        Id = id;
        AccountNumber = accountNumber;
        AccountType = accountType;
        Balance = balance;
        CreationDate = creationDate;
        PrimaryOwnerId = primaryOwnerId;
    }
}