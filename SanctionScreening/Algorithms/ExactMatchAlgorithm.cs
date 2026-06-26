using SanctionScreening.API.Helpers;

namespace SanctionScreening.API.Algorithms;

public class ExactMatchAlgorithm
{
    public double Calculate(string inputName, string entityName)
    {
        var input = TextNormalizer.Normalize(inputName);
        var entity = TextNormalizer.Normalize(entityName);

        if (input == entity)
            return 100;

        return 0;
    }
}