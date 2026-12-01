namespace Internetbank.Core;

public class Customer : UserBase
{
    public string PhoneNr { get; private set; }

    public Customer(int id, string fName, string lName, string ssn, string email, string address, string phoneNr)
        : base(id, fName, lName, ssn, email, address)
    {
        PhoneNr = phoneNr;
    }

}