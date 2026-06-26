using SanctionScreening.API.Entities;

namespace SanctionScreening.API.Algorithms;

public class DobMatchAlgorithm
{
    public double Calculate(DateTime? inputDob, SanctionEntity entity)
    {
        if (inputDob == null || entity.DateOfBirth == null)
            return 0;

        var input = inputDob.Value.Date;
        var entityDob = entity.DateOfBirth.Value.Date;

        if (input == entityDob)
            return 100;

        if (input.Year == entityDob.Year)
            return 50;

        return 0;
    }
}