namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Transactions;
using Internetbank.Core.Interfaces;

public class TransactionRepo : BaseRepo, ITransactionRepo
{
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

    public int ExecuteTransfer(Transaction transaction)
    {
        if (transaction.FromAccountId is null || transaction.ToAccountId is null)
            throw new ArgumentException("En överföring måste ha både avsändar- och mottagarkonto.");

        using var connection = OpenConnection();
        using var dbTransaction = connection.BeginTransaction();

        try
        {
            // Lock both accounts in consistent Id order to prevent deadlocks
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

    public int ExecuteDeposit(Transaction transaction)
    {
        if (transaction.ToAccountId is null)
            throw new ArgumentException("En insättning måste ha ett mottagarkonto.");

        using var connection = OpenConnection();
        using var dbTransaction = connection.BeginTransaction();

        try
        {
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
