namespace Internetbank.Core.Enums;

// roller man kan ha på ett bankkonto, siffrorna matchar Role-tabellen i databasen
public enum Role
{
    Owner = 1,
    CoOwner = 2,
    Child = 3
}