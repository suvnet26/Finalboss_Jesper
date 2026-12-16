using Internetbank.Core.Enums;
namespace Internetbank.Core.Entities.Accounts;

// kopplar ihop en kund med ett konto, med vilken roll dom har och eventuell daglig gräns
public class AccountPermission
{
    public int CustomerId { get; private set; }
    public int AccountId { get; private set; }
    public Role RoleId { get; private set; }
    // null betyder att det inte finns nån daglig gräns
    public decimal? DailyLimit { get; private set; }

    // behövs för Dapper
    private AccountPermission(){}

    public AccountPermission(int customerId, int accountId, Role roleId, decimal? dailyLimit)
    {
        // kollar så att id:n och rollen är giltiga direkt när objektet skapas
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(accountId);
        if (!Enum.IsDefined(typeof(Role), roleId))
        {
            throw new ArgumentOutOfRangeException(nameof(roleId), "Ogiltig roll angiven.");
        }
        ValidateDailyLimit(dailyLimit);

        CustomerId = customerId;
        AccountId = accountId;
        RoleId = roleId;
        DailyLimit = dailyLimit;
    }

    public void UpdateDailyLimit(decimal? newDailyLimit)
    {
        ValidateDailyLimit(newDailyLimit);
        DailyLimit = newDailyLimit;
    }

    public void UpdateRole(Role newRoleId)
    {
        if (!Enum.IsDefined(typeof(Role), newRoleId))
        {
            throw new ArgumentOutOfRangeException(nameof(newRoleId), "Ogiltig roll angiven.");
        }
        RoleId = newRoleId;
    }

    // kollar att dagliga gränsen inte är 0/negativ och har max 2 decimaler (ören)
    private static void ValidateDailyLimit(decimal? dailyLimit)
    {
        if (dailyLimit is null)
            return;

        if (dailyLimit.Value <= 0)
            throw new ArgumentOutOfRangeException(nameof(dailyLimit), "Daglig gräns måste vara större än 0.");

        if (decimal.Round(dailyLimit.Value, 2) != dailyLimit.Value)
            throw new ArgumentException("Daglig gräns får ha högst två decimaler.", nameof(dailyLimit));
    }
}