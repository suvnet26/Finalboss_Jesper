namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Accounts;
using Internetbank.Core.Interfaces;

// sköter CRUD mot tabellen AccountPermissions (lägga till, hämta, ändra och ta bort behörigheter)
public class AccountPermissionRepo : BaseRepo, IAccountPermissionRepo
{
    public AccountPermissionRepo(string connectionString) : base(connectionString) { }

    // lägger till en ny behörighet för en kund på ett konto
    public void Add(AccountPermission permission)
    {
        const string sql = """
            INSERT INTO AccountPermissions (CustomerId, AccountId, RoleId, DailyLimit)
            VALUES (@CustomerId, @AccountId, @RoleId, @DailyLimit);
            """;

        using var connection = OpenConnection();
        connection.Execute(sql, new
        {
            permission.CustomerId,
            permission.AccountId,
            RoleId = (int)permission.RoleId, // gör om enumen till en int för databasen
            permission.DailyLimit
        });
    }

    // hämtar behörigheten för en specifik kund på ett specifikt konto
    public AccountPermission? Get(int accountId, int customerId)
    {
        const string sql = """
            SELECT CustomerId, AccountId, RoleId, DailyLimit
            FROM AccountPermissions
            WHERE AccountId = @AccountId
              AND CustomerId = @CustomerId;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<AccountPermission>(
            sql,
            new { AccountId = accountId, CustomerId = customerId });
    }

    public IEnumerable<AccountPermission> GetByAccountId(int accountId)
    {
        const string sql = """
            SELECT CustomerId, AccountId, RoleId, DailyLimit
            FROM AccountPermissions
            WHERE AccountId = @AccountId
            ORDER BY RoleId, CustomerId;
            """;

        using var connection = OpenConnection();
        return connection.Query<AccountPermission>(sql, new { AccountId = accountId });
    }

    public IEnumerable<AccountPermission> GetByCustomerId(int customerId)
    {
        const string sql = """
            SELECT CustomerId, AccountId, RoleId, DailyLimit
            FROM AccountPermissions
            WHERE CustomerId = @CustomerId
            ORDER BY RoleId, AccountId;
            """;

        using var connection = OpenConnection();
        return connection.Query<AccountPermission>(sql, new { CustomerId = customerId });
    }

    public void Update(AccountPermission permission)
    {
        const string sql = """
            UPDATE AccountPermissions
            SET RoleId     = @RoleId,
                DailyLimit = @DailyLimit
            WHERE AccountId = @AccountId
              AND CustomerId = @CustomerId;
            """;

        using var connection = OpenConnection();
        connection.Execute(sql, new
        {
            permission.AccountId,
            permission.CustomerId,
            RoleId = (int)permission.RoleId,
            permission.DailyLimit
        });
    }

    public void Delete(int accountId, int customerId)
    {
        const string sql = """
            DELETE FROM AccountPermissions
            WHERE AccountId = @AccountId
              AND CustomerId = @CustomerId;
            """;

        using var connection = OpenConnection();
        connection.Execute(sql, new { AccountId = accountId, CustomerId = customerId });
    }
}
