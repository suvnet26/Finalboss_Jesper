namespace Internetbank.Core.Services;

using Internetbank.Core.Constants;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Interfaces;

// sköter alla regler runt överföringar, insättningar och uttag (typ saldo, behörighet och daglig gräns)
public class TransactionService : ITransactionService
{
    private const int MaxMessageLength = 128;
    private const int MaxExternalSourceLength = 64;

    private readonly ITransactionRepo _transactionRepo;
    private readonly IAccountRepo _accountRepo;
    private readonly IAccountPermissionRepo _accountPermissionRepo;
    private readonly IAdminRepo _adminRepo;

    public TransactionService(
        ITransactionRepo transactionRepo,
        IAccountRepo accountRepo,
        IAccountPermissionRepo accountPermissionRepo,
        IAdminRepo adminRepo)
    {
        _transactionRepo = transactionRepo;
        _accountRepo = accountRepo;
        _accountPermissionRepo = accountPermissionRepo;
        _adminRepo = adminRepo;
    }

    // --- Transaktioner som en kund gör ---

    // för över pengar från ett konto till ett annat
    public Transaction Transfer(int fromAccountId, int toAccountId, int initiatedByCustomerId, decimal amount, string? message = null)
    {
        ValidateAmount(amount);

        if (fromAccountId == toAccountId)
            throw new ArgumentException("Du kan inte överföra pengar till samma konto.");

        string? normalizedMessage = NormalizeMessage(message);

        // kunden måste ha behörighet på från-kontot (till-kontot kan tillhöra vem som helst)
        AccountPermission permission = GetRequiredPermission(fromAccountId, initiatedByCustomerId);

        Account fromAccount = _accountRepo.GetById(fromAccountId)
            ?? throw new InvalidOperationException("Avsändarkontot hittades inte.");

        if (_accountRepo.GetById(toAccountId) is null)
            throw new InvalidOperationException("Mottagarkontot hittades inte.");

        // kollar både daglig gräns och att det finns nog med pengar på kontot
        DateTime now = DateTime.Now;
        ValidateDailyLimit(permission, amount, now);
        ValidateSufficientBalance(fromAccount, amount);

        var transaction = new Transaction(
            id: 0,
            fromAccountId: fromAccountId,
            toAccountId: toAccountId,
            externalSource: null,
            amount: amount,
            transactionDate: now,
            message: normalizedMessage,
            transactionType: TransactionTypes.Transfer,
            initiatedByCustomerId: initiatedByCustomerId,
            initiatedByAdminId: null);

        // skickar vidare till repot som gör själva databas-transaktionen, sen lägger vi på det nya id:t
        int newId = _transactionRepo.ExecuteTransfer(transaction);
        return transaction with { Id = newId };
    }

    // sätter in pengar på ett konto från en extern källa (t.ex. Swish eller bankomat)
    public Transaction Deposit(int toAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null)
    {
        ValidateAmount(amount);
        string normalizedSource = NormalizeExternalSource(externalSource);
        string? normalizedMessage = NormalizeMessage(message);

        // kunden får bara sätta in pengar på konton den har tillgång till
        GetRequiredPermission(toAccountId, initiatedByCustomerId);

        if (_accountRepo.GetById(toAccountId) is null)
            throw new InvalidOperationException("Kontot hittades inte.");

        var transaction = new Transaction(
            id: 0,
            fromAccountId: null,
            toAccountId: toAccountId,
            externalSource: normalizedSource,
            amount: amount,
            transactionDate: DateTime.Now,
            message: normalizedMessage,
            transactionType: TransactionTypes.Deposit,
            initiatedByCustomerId: initiatedByCustomerId,
            initiatedByAdminId: null);

        int newId = _transactionRepo.ExecuteDeposit(transaction);
        return transaction with { Id = newId };
    }

    // tar ut pengar från ett konto (kollar både behörighet, daglig gräns och saldo)
    public Transaction Withdraw(int fromAccountId, int initiatedByCustomerId, decimal amount, string externalSource, string? message = null)
    {
        ValidateAmount(amount);
        string normalizedSource = NormalizeExternalSource(externalSource);
        string? normalizedMessage = NormalizeMessage(message);

        AccountPermission permission = GetRequiredPermission(fromAccountId, initiatedByCustomerId);

        Account fromAccount = _accountRepo.GetById(fromAccountId)
            ?? throw new InvalidOperationException("Kontot hittades inte.");

        DateTime now = DateTime.Now;
        ValidateDailyLimit(permission, amount, now);
        ValidateSufficientBalance(fromAccount, amount);

        var transaction = new Transaction(
            id: 0,
            fromAccountId: fromAccountId,
            toAccountId: null,
            externalSource: normalizedSource,
            amount: amount,
            transactionDate: now,
            message: normalizedMessage,
            transactionType: TransactionTypes.Withdrawal,
            initiatedByCustomerId: initiatedByCustomerId,
            initiatedByAdminId: null);

        int newId = _transactionRepo.ExecuteWithdrawal(transaction);
        return transaction with { Id = newId };
    }

    // --- Transaktioner som en admin gör (hoppar över daglig gräns men kollar fortfarande saldo) ---

    public Transaction AdminTransfer(int fromAccountId, int toAccountId, int initiatedByAdminId, decimal amount, string? message = null)
    {
        ValidateAmount(amount);

        if (fromAccountId == toAccountId)
            throw new ArgumentException("Det går inte att överföra pengar till samma konto.");

        string? normalizedMessage = NormalizeMessage(message);
        ValidateAdminExists(initiatedByAdminId);

        Account fromAccount = _accountRepo.GetById(fromAccountId)
            ?? throw new InvalidOperationException("Avsändarkontot hittades inte.");

        if (_accountRepo.GetById(toAccountId) is null)
            throw new InvalidOperationException("Mottagarkontot hittades inte.");

        ValidateSufficientBalance(fromAccount, amount);

        var transaction = new Transaction(
            id: 0,
            fromAccountId: fromAccountId,
            toAccountId: toAccountId,
            externalSource: null,
            amount: amount,
            transactionDate: DateTime.Now,
            message: normalizedMessage,
            transactionType: TransactionTypes.Transfer,
            initiatedByCustomerId: null,
            initiatedByAdminId: initiatedByAdminId);

        int newId = _transactionRepo.ExecuteTransfer(transaction);
        return transaction with { Id = newId };
    }

    public Transaction AdminDeposit(int toAccountId, int initiatedByAdminId, decimal amount, string externalSource, string? message = null)
    {
        ValidateAmount(amount);
        string normalizedSource = NormalizeExternalSource(externalSource);
        string? normalizedMessage = NormalizeMessage(message);
        ValidateAdminExists(initiatedByAdminId);

        if (_accountRepo.GetById(toAccountId) is null)
            throw new InvalidOperationException("Kontot hittades inte.");

        var transaction = new Transaction(
            id: 0,
            fromAccountId: null,
            toAccountId: toAccountId,
            externalSource: normalizedSource,
            amount: amount,
            transactionDate: DateTime.Now,
            message: normalizedMessage,
            transactionType: TransactionTypes.Deposit,
            initiatedByCustomerId: null,
            initiatedByAdminId: initiatedByAdminId);

        int newId = _transactionRepo.ExecuteDeposit(transaction);
        return transaction with { Id = newId };
    }

    public Transaction AdminWithdraw(int fromAccountId, int initiatedByAdminId, decimal amount, string externalSource, string? message = null)
    {
        ValidateAmount(amount);
        string normalizedSource = NormalizeExternalSource(externalSource);
        string? normalizedMessage = NormalizeMessage(message);
        ValidateAdminExists(initiatedByAdminId);

        Account fromAccount = _accountRepo.GetById(fromAccountId)
            ?? throw new InvalidOperationException("Kontot hittades inte.");

        ValidateSufficientBalance(fromAccount, amount);

        var transaction = new Transaction(
            id: 0,
            fromAccountId: fromAccountId,
            toAccountId: null,
            externalSource: normalizedSource,
            amount: amount,
            transactionDate: DateTime.Now,
            message: normalizedMessage,
            transactionType: TransactionTypes.Withdrawal,
            initiatedByCustomerId: null,
            initiatedByAdminId: initiatedByAdminId);

        int newId = _transactionRepo.ExecuteWithdrawal(transaction);
        return transaction with { Id = newId };
    }

    // --- Hämta historik och kolla daglig gräns ---

    public Transaction? GetById(int transactionId)
    {
        return _transactionRepo.GetById(transactionId);
    }

    public IEnumerable<Transaction> GetAccountHistory(int accountId, DateTime? from = null, DateTime? to = null)
    {
        return _transactionRepo.GetByAccountId(accountId, from, to);
    }

    public IEnumerable<Transaction> GetCustomerHistory(int customerId, DateTime? from = null, DateTime? to = null)
    {
        return _transactionRepo.GetByCustomerId(customerId, from, to);
    }

    public IEnumerable<Transaction> GetAdminHistory(int adminId, DateTime? from = null, DateTime? to = null)
    {
        return _transactionRepo.GetByAdminId(adminId, from, to);
    }

    public IEnumerable<Transaction> GetAll(DateTime? from = null, DateTime? to = null)
    {
        return _transactionRepo.GetAll(from, to);
    }

    // räknar ut hur mycket pengar kunden har kvar av sin dagliga gräns idag
    public decimal? GetRemainingDailyLimit(int accountId, int customerId)
    {
        AccountPermission permission = GetRequiredPermission(accountId, customerId);

        if (permission.DailyLimit is null)
            return null;

        decimal spentToday = _transactionRepo.GetDailyOutgoingTotal(
            accountId,
            customerId,
            DateOnly.FromDateTime(DateTime.Now));

        // Math.Max så det inte blir ett minusbelopp om gränsen sänkts efteråt
        return Math.Max(0m, permission.DailyLimit.Value - spentToday);
    }

    // --- Privata hjälpmetoder som kollar så allt är okej innan vi sparar ---

    // beloppet måste vara större än 0 och ha max 2 decimaler
    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Beloppet måste vara större än 0.");

        if (decimal.Round(amount, 2) != amount)
            throw new ArgumentException("Beloppet får ha högst två decimaler.", nameof(amount));
    }

    // fixar meddelandet och kollar så det inte är för långt
    private static string? NormalizeMessage(string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return null;

        string trimmed = message.Trim();
        if (trimmed.Length > MaxMessageLength)
            throw new ArgumentException($"Meddelandet får vara högst {MaxMessageLength} tecken långt.", nameof(message));

        return trimmed;
    }

    private static string NormalizeExternalSource(string externalSource)
    {
        string trimmed = externalSource?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(trimmed))
            throw new ArgumentException("Extern källa måste anges.", nameof(externalSource));

        if (trimmed.Length > MaxExternalSourceLength)
            throw new ArgumentException($"Extern källa får vara högst {MaxExternalSourceLength} tecken lång.", nameof(externalSource));

        return trimmed;
    }

    // hämtar behörigheten och kastar fel direkt om kunden inte får röra kontot
    private AccountPermission GetRequiredPermission(int accountId, int customerId)
    {
        return _accountPermissionRepo.Get(accountId, customerId)
            ?? throw new UnauthorizedAccessException("Du saknar behörighet för det valda kontot.");
    }

    // kollar om dagens utgående pengar + det nya beloppet går över den dagliga gränsen
    private void ValidateDailyLimit(AccountPermission permission, decimal amount, DateTime now)
    {
        if (permission.DailyLimit is null)
            return;

        decimal spentToday = _transactionRepo.GetDailyOutgoingTotal(
            permission.AccountId,
            permission.CustomerId,
            DateOnly.FromDateTime(now));

        if (spentToday + amount > permission.DailyLimit.Value)
        {
            decimal remaining = Math.Max(0m, permission.DailyLimit.Value - spentToday);
            throw new InvalidOperationException(
                $"Beloppet överskrider din dagliga gräns ({permission.DailyLimit.Value:N2} kr). Kvarvarande gräns idag: {remaining:N2} kr.");
        }
    }

    private static void ValidateSufficientBalance(Account account, decimal amount)
    {
        if (account.Balance < amount)
            throw new InvalidOperationException($"Otillräckligt saldo. Tillgängligt saldo: {account.Balance:N2} kr.");
    }

    private void ValidateAdminExists(int adminId)
    {
        if (_adminRepo.GetById(adminId) is null)
            throw new InvalidOperationException("Administratören hittades inte.");
    }
}
