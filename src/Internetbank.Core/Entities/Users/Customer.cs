namespace Internetbank.Core.Entities.Users;

// kundklass som ärver från UserBase och lägger till telefonnummer
public class Customer : UserBase
{
    public string PhoneNr { get; private set; }

    // tom konstruktor för Dapper
    private Customer()
    {
        PhoneNr = string.Empty;
    }

    public Customer(int id, string fName, string lName, string ssn, string email, string address, string phoneNr)
        : base(id, fName, lName, ssn, email, address)
    {
        PhoneNr = phoneNr;
    }

    public void UpdateContactInfo(string email, string address, string phoneNr)
    {
        Email = email;
        Address = address;
        PhoneNr = phoneNr;
    }

    public void UpdateDetails(string fName, string lName, string email, string address, string phoneNr)
    {
        FName = fName;
        LName = lName;
        Email = email;
        Address = address;
        PhoneNr = phoneNr;
    }
}