namespace Internetbank.Core.Validation;

using System.Globalization;

public static class SsnValidator
{
    /// <summary>
    /// Validates and normalizes a Swedish SSN to YYYYMMDD-XXXX format.
    /// Rejects 10-digit formats (YYMMDDXXXX) because the century is ambiguous.
    /// </summary>
    public static string NormalizeAndValidate(string ssn)
    {
        string trimmed = ssn?.Trim() ?? string.Empty;

        // Allow either "YYYYMMDD-XXXX" (13 chars with '-' at index 8) or "YYYYMMDDXXXX" (12 digits)
        bool hasDash = trimmed.Length == 13 && trimmed[8] == '-';
        bool noDash = trimmed.Length == 12;

        if (!hasDash && !noDash)
            throw new ArgumentException("Ogiltigt personnummer. Ange formatet ÅÅÅÅMMDD-XXXX (t.ex. 19850612-4321).");

        string digitsOnly = hasDash ? trimmed.Remove(8, 1) : trimmed;

        // Every remaining character must be a digit (0-9)
        if (!digitsOnly.All(char.IsDigit))
            throw new ArgumentException("Ogiltigt personnummer. Ange formatet ÅÅÅÅMMDD-XXXX (t.ex. 19850612-4321).");

        // Check that the first 8 digits form a real calendar date (not in the future)
        string datePart = digitsOnly.Substring(0, 8);
        if (!DateOnly.TryParseExact(datePart, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly birthDate)
            || birthDate > DateOnly.FromDateTime(DateTime.Today))
        {
            throw new ArgumentException("Ogiltigt födelsedatum i personnumret. Ange formatet ÅÅÅÅMMDD-XXXX (t.ex. 19850612-4321).");
        }

        // Always return the canonical "YYYYMMDD-XXXX" format
        return $"{datePart}-{digitsOnly.Substring(8, 4)}";
    }

    /// <summary>
    /// Normalizes a 12-digit SSN (YYYYMMDDXXXX) to YYYYMMDD-XXXX for lookups without throwing.
    /// </summary>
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
