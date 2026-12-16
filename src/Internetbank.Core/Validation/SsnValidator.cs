namespace Internetbank.Core.Validation;

using System.Globalization;

// hjälpklass som kollar att personnummer är rätt skrivna och fixar formatet
public static class SsnValidator
{
    // kollar så personnumret är giltigt och gör alltid om det till ÅÅÅÅMMDD-XXXX
    // vi tillåter inte 10 siffror eftersom man inte vet vilket århundrade personen är född
    public static string NormalizeAndValidate(string ssn)
    {
        string trimmed = ssn?.Trim() ?? string.Empty;

        // man får skriva både med bindestreck (13 tecken) eller utan (12 siffror)
        bool hasDash = trimmed.Length == 13 && trimmed[8] == '-';
        bool noDash = trimmed.Length == 12;

        if (!hasDash && !noDash)
            throw new ArgumentException("Ogiltigt personnummer. Ange formatet ÅÅÅÅMMDD-XXXX (t.ex. 19850612-4321).");

        // plockar bort bindestrecket tillfälligt så vi kan kolla att resten bara är siffror
        string digitsOnly = hasDash ? trimmed.Remove(8, 1) : trimmed;

        if (!digitsOnly.All(char.IsDigit))
            throw new ArgumentException("Ogiltigt personnummer. Ange formatet ÅÅÅÅMMDD-XXXX (t.ex. 19850612-4321).");

        // kollar att dom första 8 siffrorna faktiskt är ett riktigt datum och inte i framtiden
        string datePart = digitsOnly.Substring(0, 8);
        if (!DateOnly.TryParseExact(datePart, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly birthDate)
            || birthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException("Ogiltigt födelsedatum i personnumret. Ange formatet ÅÅÅÅMMDD-XXXX (t.ex. 19850612-4321).");
        }

        // skickar alltid tillbaka i samma format med bindestreck så det ser likadant ut i databasen
        return $"{datePart}-{digitsOnly.Substring(8, 4)}";
    }

    // används när man söker eller loggar in, lägger in bindestreck om man skrivit 12 siffror men kastar inget fel
    public static string NormalizeForLookup(string ssn)
    {
        string trimmed = ssn?.Trim() ?? string.Empty;
        if (trimmed.Length == 12 && trimmed.All(char.IsDigit))
        {
            return $"{trimmed.Substring(0, 8)}-{trimmed.Substring(8, 4)}";
        }

        return trimmed;
    }
}
