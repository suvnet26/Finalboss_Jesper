namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Interfaces;

// sköter alla penga-transaktioner i databasen (superviktig klass eftersom saldon ändras här)
public class TransactionRepo : BaseRepo, ITransactionRepo
{
    // återanvänder samma INSERT-fråga för både överföring, insättning och uttag
    private const string InsertTransactionSql = """
        INSERT INTO Transactions (
            FromAccountId,
            ToAccountId,
            ExternalSource,
            Amount,
            TransactionDate,
            Message,
            TransactionType,
            InitiatedByCustomerId,
            InitiatedByAdminId)
        VALUES (
            @FromAccountId,
            @ToAccountId,
            @ExternalSource,
            @Amount,
            @TransactionDate,
            @Message,
            @TransactionType,
            @InitiatedByCustomerId,
            @InitiatedByAdminId);
        SELECT LAST_INSERT_ID();
        """;

    public TransactionRepo(string connectionString) : base(connectionString) { }

    public Transaction? GetById(int id)
    {
        const string sql = """
            SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
            FROM Transactions
            WHERE Id = @Id;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Transaction>(sql, new { Id = id });
    }

    // gör en överföring i en SQL-transaktion så pengar aldrig kan dras utan att komma fram
    public int ExecuteTransfer(Transaction transaction)
    {
        if (transaction.FromAccountId is null || transaction.ToAccountId is null)
            throw new ArgumentException("En överföring måste ha både avsändar- och mottagarkonto.");

        using var connection = OpenConnection();
        using var dbTransaction = connection.BeginTransaction();

        try
        {
            // låser båda kontona i samma ordning (ORDER BY Id ASC) med FOR UPDATE så två samtidiga överföringar inte krockar (deadlock)
            const string lockSql = """
                SELECT Id
                FROM Account
                WHERE Id IN (@FromAccountId, @ToAccountId)
                ORDER BY Id ASC
                FOR UPDATE;
                """;

            List<int> lockedIds = connection.Query<int>(
                lockSql,
                new { transaction.FromAccountId, transaction.ToAccountId },
                dbTransaction).ToList();

            if (lockedIds.Count != 2)
                throw new InvalidOperationException("Ett eller båda kontona hittades inte.");

            // drar pengar från avsändaren, men bara om saldot faktiskt räcker (extra säkerhetskoll i SQL)
            const string debitSql = """
                UPDATE Account
                SET Balance = Balance - @Amount
                WHERE Id = @FromAccountId
                  AND Balance >= @Amount;
                """;

            int debitedRows = connection.Execute(
                debitSql,
                new { transaction.FromAccountId, transaction.Amount },
                dbTransaction);

            if (debitedRows == 0)
                throw new InvalidOperationException("Otillräckligt saldo på avsändarkontot.");

            // lägger till pengarna på mottagarkontot
            const string creditSql = """
                UPDATE Account
                SET Balance = Balance + @Amount
                WHERE Id = @ToAccountId;
                """;

            int creditedRows = connection.Execute(
                creditSql,
                new { transaction.ToAccountId, transaction.Amount },
                dbTransaction);

            if (creditedRows == 0)
                throw new InvalidOperationException("Mottagarkontot hittades inte.");

            // sparar själva kvittot/raden i Transactions-tabellen
            int newTransactionId = connection.ExecuteScalar<int>(
                InsertTransactionSql,
                transaction,
                dbTransaction);

            // allt gick bra -> spara alltihop på riktigt
            dbTransaction.Commit();
            return newTransactionId;
        }
        catch
        {
            // om nåt går fel så backar vi allt så inga pengar försvinner
            dbTransaction.Rollback();
            throw;
        }
    }

    // sätter in pengar på ett konto och sparar transaktionen i samma SQL-transaktion
    public int ExecuteDeposit(Transaction transaction)
    {
        if (transaction.ToAccountId is null)
            throw new ArgumentException("En insättning måste ha ett mottagarkonto.");

        using var connection = OpenConnection();
        using var dbTransaction = connection.BeginTransaction();

        try
        {
            // låser kontoraden medan vi uppdaterar saldot
            const string lockSql = """
                SELECT Id
                FROM Account
                WHERE Id = @ToAccountId
                FOR UPDATE;
                """;

            int? lockedId = connection.QuerySingleOrDefault<int?>(
                lockSql,
                new { transaction.ToAccountId },
                dbTransaction);

            if (lockedId is null)
                throw new InvalidOperationException("Kontot hittades inte.");

            const string creditSql = """
                UPDATE Account
                SET Balance = Balance + @Amount
                WHERE Id = @ToAccountId;
                """;

            connection.Execute(
                creditSql,
                new { transaction.ToAccountId, transaction.Amount },
                dbTransaction);

            int newTransactionId = connection.ExecuteScalar<int>(
                InsertTransactionSql,
                transaction,
                dbTransaction);

            dbTransaction.Commit();
            return newTransactionId;
        }
        catch
        {
            dbTransaction.Rollback();
            throw;
        }
    }

    // tar ut pengar från ett konto och sparar transaktionen (med saldo-koll och rollback om nåt blir fel)
    public int ExecuteWithdrawal(Transaction transaction)
    {
        if (transaction.FromAccountId is null)
            throw new ArgumentException("Ett uttag måste ha ett avsändarkonto.");

        using var connection = OpenConnection();
        using var dbTransaction = connection.BeginTransaction();

        try
        {
            const string lockSql = """
                SELECT Id
                FROM Account
                WHERE Id = @FromAccountId
                FOR UPDATE;
                """;

            int? lockedId = connection.QuerySingleOrDefault<int?>(
                lockSql,
                new { transaction.FromAccountId },
                dbTransaction);

            if (lockedId is null)
                throw new InvalidOperationException("Kontot hittades inte.");

            const string debitSql = """
                UPDATE Account
                SET Balance = Balance - @Amount
                WHERE Id = @FromAccountId
                  AND Balance >= @Amount;
                """;

            int debitedRows = connection.Execute(
                debitSql,
                new { transaction.FromAccountId, transaction.Amount },
                dbTransaction);

            if (debitedRows == 0)
                throw new InvalidOperationException("Otillräckligt saldo på kontot.");

            int newTransactionId = connection.ExecuteScalar<int>(
                InsertTransactionSql,
                transaction,
                dbTransaction);

            dbTransaction.Commit();
            return newTransactionId;
        }
        catch
        {
            dbTransaction.Rollback();
            throw;
        }
    }

    // hämtar alla transaktioner för ett konto (både inkommande och utgående), nyaste först
    public IEnumerable<Transaction> GetByAccountId(int accountId, DateTime? from = null, DateTime? to = null)
    {
        const string sql = """
            SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
            FROM Transactions
            WHERE (FromAccountId = @AccountId OR ToAccountId = @AccountId)
              AND (@From IS NULL OR TransactionDate >= @From)
              AND (@To IS NULL OR TransactionDate < @To)
            ORDER BY TransactionDate DESC, Id DESC;
            """;

        using var connection = OpenConnection();
        return connection.Query<Transaction>(sql, new { AccountId = accountId, From = from, To = to });
    }

    public IEnumerable<Transaction> GetByCustomerId(int customerId, DateTime? from = null, DateTime? to = null)
    {
        const string sql = """
            SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
            FROM Transactions
            WHERE InitiatedByCustomerId = @CustomerId
              AND (@From IS NULL OR TransactionDate >= @From)
              AND (@To IS NULL OR TransactionDate < @To)
            ORDER BY TransactionDate DESC, Id DESC;
            """;

        using var connection = OpenConnection();
        return connection.Query<Transaction>(sql, new { CustomerId = customerId, From = from, To = to });
    }

    public IEnumerable<Transaction> GetByAdminId(int adminId, DateTime? from = null, DateTime? to = null)
    {
        const string sql = """
            SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
            FROM Transactions
            WHERE InitiatedByAdminId = @AdminId
              AND (@From IS NULL OR TransactionDate >= @From)
              AND (@To IS NULL OR TransactionDate < @To)
            ORDER BY TransactionDate DESC, Id DESC;
            """;

        using var connection = OpenConnection();
        return connection.Query<Transaction>(sql, new { AdminId = adminId, From = from, To = to });
    }

    public IEnumerable<Transaction> GetAll(DateTime? from = null, DateTime? to = null)
    {
        const string sql = """
            SELECT Id, FromAccountId, ToAccountId, ExternalSource, Amount, TransactionDate, Message, TransactionType, InitiatedByCustomerId, InitiatedByAdminId
            FROM Transactions
            WHERE (@From IS NULL OR TransactionDate >= @From)
              AND (@To IS NULL OR TransactionDate < @To)
            ORDER BY TransactionDate DESC, Id DESC;
            """;

        using var connection = OpenConnection();
        return connection.Query<Transaction>(sql, new { From = from, To = to });
    }

    // summerar ihop hur mycket pengar en kund redan skickat/tagit ut idag (COALESCE gör så det blir 0 istället för null)
    public decimal GetDailyOutgoingTotal(int accountId, int customerId, DateOnly date, string? transactionType = null)
    {
        const string sql = """
            SELECT COALESCE(SUM(Amount), 0)
            FROM Transactions
            WHERE FromAccountId = @AccountId
              AND InitiatedByCustomerId = @CustomerId
              AND TransactionDate >= @StartOfDay
              AND TransactionDate < @EndOfDay
              AND (@TransactionType IS NULL OR TransactionType = @TransactionType);
            """;

        DateTime startOfDay = date.ToDateTime(TimeOnly.MinValue);
        DateTime endOfDay = date.AddDays(1).ToDateTime(TimeOnly.MinValue);

        using var connection = OpenConnection();
        return connection.ExecuteScalar<decimal>(sql, new
        {
            AccountId = accountId,
            CustomerId = customerId,
            StartOfDay = startOfDay,
            EndOfDay = endOfDay,
            TransactionType = transactionType
        });
    }
}
