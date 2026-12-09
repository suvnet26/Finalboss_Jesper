namespace Internetbank.Core.Entities.Users;

public class Admin : UserBase
{
    private Admin(){}
    public Admin(int id, string fName, string lName, string ssn, string email, string address)
        : base(id, fName, lName, ssn, email, address)
    {
    }

    public void UpdateContactInfo(string email, string address)
    {
        Email = email;
        Address = address;
    }

    public void UpdateDetails(string fName, string lName, string email, string address)
    {
        FName = fName;
        LName = lName;
        Email = email;
        Address = address;
    }
}