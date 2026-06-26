using SanctionScreening.API.Entities;

namespace SanctionScreening.API.Data;

public static class SanctionDataStore
{
    public static List<SanctionEntity> Sanctions = new()
    {
        new SanctionEntity { Id = 1, FullName = "Osama Bin Laden", Nationality = "Saudi Arabia" },
        new SanctionEntity { Id = 2, FullName = "John Doe", Nationality = "USA" }
    };
}
