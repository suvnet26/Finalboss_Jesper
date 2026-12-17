namespace Internetbank.Core.Entities.Users;

// basklass för både Customer och Admin så vi slipper skriva samma egenskaper två gånger (arv)
public abstract class UserBase
{
    public int Id { get; protected set;}
    public string FName { get; protected set; }
    public string LName { get; protected set; }
    public string SSN { get; protected set; }
    public string Email { get; protected set; }
    public string Address { get; protected set; }

    protected UserBase()
    {
        FName = string.Empty;
        LName = string.Empty;
        SSN = string.Empty;
        Email = string.Empty;
        Address = string.Empty;
    }

    protected UserBase(int id, string fName, string lName, string ssn, string email, string address)
    {
        Id = id;
        FName = fName;
        LName = lName;
        SSN = ssn;
        Email = email;
        Address = address;
    }
}