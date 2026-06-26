namespace SanctionScreening.API.Services;

public class NameNormalizationService
{
    public string Normalize(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        name = name.ToLower().Trim();

        while (name.Contains("  "))
            name = name.Replace("  ", " ");

        return name;
    }
}