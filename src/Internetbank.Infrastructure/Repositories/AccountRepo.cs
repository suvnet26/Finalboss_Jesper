namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Enums;
using Internetbank.Core.Interfaces;

public class AccountRepo : BaseRepo, IAccountRepo
{
    public AccountRepo(string connectionString) : base(connectionString) { }

    public int CreateWithOwnerPermission(Account account)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            const string insertAccountSql = """
                INSERT INTO Account (AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId)
                VALUES (@AccountNumber, @AccountType, @Balance, @CreationDate, @PrimaryOwnerId);
                SELECT LAST_INSERT_ID();
                """;

            int accountId = connection.ExecuteScalar<int>(insertAccountSql, account, transaction);

            const string insertPermissionSql = """
                INSERT INTO AccountPermissions (CustomerId, AccountId, RoleId, DailyLimit)
                VALUES (@CustomerId, @AccountId, @RoleId, NULL);
                """;

            connection.Execute(
                insertPermissionSql,
                new
                {
                    CustomerId = account.PrimaryOwnerId,
                    AccountId = accountId,
                    RoleId = (int)Role.Owner
                },
                transaction);

            transaction.Commit();
            return accountId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public Account? GetById(int id)
    {
        const string sql = """
            SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
            FROM Account
            WHERE Id = @Id;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Account>(sql, new { Id = id });
    }

    public Account? GetByAccountNumber(string accountNumber)
    {
        const string sql = """
            SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
            FROM Account
            WHERE AccountNumber = @AccountNumber;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Account>(sql, new { AccountNumber = accountNumber });
    }

    public IEnumerable<Account> GetByCustomerId(int customerId)
    {
        const string sql = """
            SELECT a.Id, a.AccountNumber, a.AccountType, a.Balance, a.CreationDate, a.PrimaryOwnerId
            FROM Account a
            INNER JOIN AccountPermissions ap ON ap.AccountId = a.Id
            WHERE ap.CustomerId = @CustomerId
            ORDER BY ap.RoleId, a.Id;
            """;

        using var connection = OpenConnection();
        return connection.Query<Account>(sql, new { CustomerId = customerId });
    }

    public IEnumerable<Account> GetAll()
    {
        const string sql = """
            SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
            FROM Account
            ORDER BY Id;
            """;

        using var connection = OpenConnection();
        return connection.Query<Account>(sql);
    }

    public IEnumerable<Account> Search(string searchTerm)
    {
        const string sql = """
            SELECT Id, AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId
            FROM Account
            WHERE AccountNumber LIKE @Search
               OR AccountType LIKE @Search
            ORDER BY Id;
            """;

        using var connection = OpenConnection();
        return connection.Query<Account>(sql, new { Search = $"%{searchTerm}%" });
    }

    public bool AccountNumberExists(string accountNumber)
    {
        const string sql = """
            SELECT EXISTS(
                SELECT 1 FROM Account WHERE AccountNumber = @AccountNumber
            );
            """;

        using var connection = OpenConnection();
        return connection.ExecuteScalar<bool>(sql, new { AccountNumber = accountNumber });
    }
}
