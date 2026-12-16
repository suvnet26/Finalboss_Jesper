namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

// databas-repo för administratörer (funkar likadant som CustomerRepo)
public class AdminRepo : BaseRepo, IAdminRepo
{
    public AdminRepo(string connectionString) : base(connectionString) { }

    // skapar admin och adminens inloggning ihop i en transaktion så båda sparas eller ingen
    public int CreateWithLogin(Admin admin, string passwordHash)
    {
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();

        try
        {
            const string insertAdminSql = """
                INSERT INTO Admin (FName, LName, SSN, Email, Address)
                VALUES (@FName, @LName, @SSN, @Email, @Address);
                SELECT LAST_INSERT_ID();
                """;

            int adminId = connection.ExecuteScalar<int>(insertAdminSql, admin, transaction);

            const string insertLoginSql = """
                INSERT INTO AdminLogin (AdminId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive)
                VALUES (@AdminId, @PasswordHash, NULL, 0, NULL, TRUE);
                """;

            connection.Execute(insertLoginSql, new { AdminId = adminId, PasswordHash = passwordHash }, transaction);

            transaction.Commit();
            return adminId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public Admin? GetById(int id)
    {
        const string sql = """
            SELECT Id, FName, LName, SSN, Email, Address
            FROM Admin
            WHERE Id = @Id;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Admin>(sql, new { Id = id });
    }

    public Admin? GetBySsn(string ssn)
    {
        const string sql = """
            SELECT Id, FName, LName, SSN, Email, Address
            FROM Admin
            WHERE SSN = @SSN;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Admin>(sql, new { SSN = ssn });
    }

    public Admin? GetByEmail(string email)
    {
        const string sql = """
            SELECT Id, FName, LName, SSN, Email, Address
            FROM Admin
            WHERE Email = @Email;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<Admin>(sql, new { Email = email });
    }

    public IEnumerable<Admin> GetAll()
    {
        throw new NotImplementedException();
    }

    public void Update(Admin admin)
    {
        throw new NotImplementedException();
    }
}
