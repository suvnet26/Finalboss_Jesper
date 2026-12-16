namespace Internetbank.Infrastructure.Repositories;

using Dapper;
using Internetbank.Core.Entities.Users;
using Internetbank.Core.Interfaces;

// hämtar och uppdaterar inloggningsuppgifter för admins i AdminLogin-tabellen
public class AdminLoginRepo : BaseRepo, IAdminLoginRepo
{
    public AdminLoginRepo(string connectionString) : base(connectionString) { }

    public AdminLogin? GetByAdminId(int adminId)
    {
        const string sql = """
            SELECT AdminId, PasswordHash, LastLogin, FailedAttempts, LockedUntil, IsActive
            FROM AdminLogin
            WHERE AdminId = @AdminId;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<AdminLogin>(sql, new { AdminId = adminId });
    }

    // joinar med Admin-tabellen så vi kan slå upp inloggningen med personnummer
    public AdminLogin? GetBySsn(string ssn)
    {
        const string sql = """
            SELECT al.AdminId, al.PasswordHash, al.LastLogin, al.FailedAttempts, al.LockedUntil, al.IsActive
            FROM AdminLogin al
            INNER JOIN Admin a ON a.Id = al.AdminId
            WHERE a.SSN = @SSN;
            """;

        using var connection = OpenConnection();
        return connection.QuerySingleOrDefault<AdminLogin>(sql, new { SSN = ssn });
    }

    public void Update(AdminLogin login)
    {
        const string sql = """
            UPDATE AdminLogin
            SET PasswordHash   = @PasswordHash,
                LastLogin      = @LastLogin,
                FailedAttempts = @FailedAttempts,
                LockedUntil    = @LockedUntil,
                IsActive       = @IsActive
            WHERE AdminId = @AdminId;
            """;

        using var connection = OpenConnection();
        connection.Execute(sql, login);
    }
}
