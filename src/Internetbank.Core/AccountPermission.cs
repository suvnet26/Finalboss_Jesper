namespace Internetbank.Core;

public class AccountPermission
{
    public int CustomerId { get; private set; }
    public int AccountId { get; private set; }
    public int RoleId { get; private set; }
    public decimal? DailyLimit { get; private set; }

    private AccountPermission(){}

    public AccountPermission(int customerId, int accountId, int roleId, decimal? dailyLimit)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(customerId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(accountId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(roleId);
        CustomerId = customerId;
        AccountId = accountId;
        RoleId = roleId;
        DailyLimit = dailyLimit;
    }

    public void UpdateDailyLimit(decimal? newDailyLimit)
    {
        DailyLimit = newDailyLimit;
    }

    public void UpdateRole(int newRoleId)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(newRoleId);
        RoleId = newRoleId;
    }
}