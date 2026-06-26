using SanctionScreening.Entities;

namespace SanctionScreening.Interfaces
{
    public interface IMatchingAlgorithm
    {
        string Name { get; }

        MatchResult Match(string inputName, string sanctionName);
    }
}
