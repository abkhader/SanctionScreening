using SanctionScreening.API.Helpers;
using SanctionScreening.API.Entities;

namespace SanctionScreening.API.Algorithms;

public class NationalityMatchAlgorithm
{
    public double Calculate(string? inputNationality, SanctionEntity entity)
    {
        if (string.IsNullOrWhiteSpace(inputNationality) ||
            string.IsNullOrWhiteSpace(entity.Nationality))
            return 0;

        var input = TextNormalizer.Normalize(inputNationality);
        var entityNationality = TextNormalizer.Normalize(entity.Nationality);

        if (input == entityNationality)
            return 100;

        return 0;
    }
}