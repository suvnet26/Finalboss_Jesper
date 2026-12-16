namespace Internetbank.Core.Services;

using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Interfaces;

// sköter logiken för bankkonton, t.ex. att öppna nya konton och slumpa fram kontonummer
public class AccountService : IAccountService
{
    // bara dom här kontotyperna är okej att öppna
    private static readonly string[] AllowedAccountTypes =
    [
        "Lönekonto",
        "Sparkonto",
        "Ungdomskonto"
    ];

    private readonly IAccountRepo _accountRepo;
    private readonly ICustomerRepo _customerRepo;

    // tar in repos via konstruktorn (dependency injection)
    public AccountService(IAccountRepo accountRepo, ICustomerRepo customerRepo)
    {
        _accountRepo = accountRepo;
        _customerRepo = customerRepo;
    }

    // öppnar ett nytt konto åt en kund med 0 kr i saldo och gör kunden till ägare
    public Account OpenAccount(int primaryOwnerId, string accountType)
    {
        accountType = accountType?.Trim() ?? string.Empty;

        if (!AllowedAccountTypes.Contains(accountType))
            throw new ArgumentException("Ogiltig kontotyp.");

        if (_customerRepo.GetById(primaryOwnerId) is null)
            throw new InvalidOperationException("Kunden hittades inte.");

        string accountNumber = GenerateUniqueAccountNumber();
        DateTime creationDate = DateTime.Today;

        // sätter id till 0 här för databasen skapar ett riktigt id automatiskt (AUTO_INCREMENT)
        var account = new Account(0, accountNumber, accountType, 0m, creationDate, primaryOwnerId);
        int newId = _accountRepo.CreateWithOwnerPermission(account);

        return new Account(newId, accountNumber, accountType, 0m, creationDate, primaryOwnerId);
    }

    public Account? GetById(int accountId)
    {
        return _accountRepo.GetById(accountId);
    }

    public Account? GetByAccountNumber(string accountNumber)
    {
        return _accountRepo.GetByAccountNumber(accountNumber?.Trim() ?? string.Empty);
    }

    public IEnumerable<Account> GetAccessibleAccounts(int customerId)
    {
        return _accountRepo.GetByCustomerId(customerId);
    }

    public IEnumerable<Account> GetAll()
    {
        return _accountRepo.GetAll();
    }

    public IEnumerable<Account> Search(string searchTerm)
    {
        return _accountRepo.Search(searchTerm?.Trim() ?? string.Empty);
    }

    // slumpar fram ett nytt kontonummer typ 8105-1234567 och kollar i databasen så ingen annan har samma
    private string GenerateUniqueAccountNumber()
    {
        string accountNumber;
        do
        {
            int suffix = Random.Shared.Next(1_000_000, 10_000_000);
            accountNumber = $"8105-{suffix}";
        }
        while (_accountRepo.AccountNumberExists(accountNumber));

        return accountNumber;
    }
}
