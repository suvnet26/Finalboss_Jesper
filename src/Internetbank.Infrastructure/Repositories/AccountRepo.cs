namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Enums;
using Internetbank.Core.Interfaces;

// sköter alla databasfrågor för bankkonton med hjälp av Dapper
public class AccountRepo : BaseRepo, IAccountRepo
{
    public AccountRepo(string connectionString) : base(connectionString) { }

    // skapar kontot OCH lägger till ägaren i AccountPermissions samtidigt i en transaktion
    public int CreateWithOwnerPermission(Account account)
    {
        // using gör att kopplingen och transaktionen stängs automatiskt när metoden är klar
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            // @-parametrar skyddar mot SQL-injection och LAST_INSERT_ID() ger oss id:t som MySQL skapade
            const string insertAccountSql = """
                INSERT INTO Account (AccountNumber, AccountType, Balance, CreationDate, PrimaryOwnerId)
                VALUES (@AccountNumber, @AccountType, @Balance, @CreationDate, @PrimaryOwnerId);
                SELECT LAST_INSERT_ID();
                """;

            int accountId = connection.ExecuteScalar<int>(insertAccountSql, account, transaction);

            // lägger direkt till skaparen som Owner (ägare) utan daglig gräns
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

            // båda sakerna gick bra, spara i databasen
            transaction.Commit();
            return accountId;
        }
        catch
        {
            // om nåt kraschar ångrar vi allt så det inte blir ett konto utan ägare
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

    // hämtar alla konton en kund har tillgång till genom att joina med AccountPermissions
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

    // söker på kontonummer eller kontotyp med LIKE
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

    // kollar snabbt om ett kontonummer redan är upptaget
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
