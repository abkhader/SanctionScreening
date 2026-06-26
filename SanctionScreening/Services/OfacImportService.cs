using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using SanctionScreening.API.Data;
using SanctionScreening.API.Entities;

namespace SanctionScreening.API.Services.Import;

public class OfacImportService
{
    private readonly ScreeningDbContext _context;

    public OfacImportService(ScreeningDbContext context)
    {
        _context = context;
    }

    public async Task ImportAsync(string filePath)
    {
        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = false,   // VERY IMPORTANT
            MissingFieldFound = null,  // Prevent errors if some rows have fewer columns
            BadDataFound = null        // Ignore malformed fields
        };

        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, config);

        while (await csv.ReadAsync())
        {
            // Read first column (index 0)
            var name = csv.GetField(1);

            if (string.IsNullOrWhiteSpace(name))
                continue;

            var entity = new SanctionEntity
            {
                FullName = name.Trim()
            };

            _context.Sanctions.Add(entity);
        }

        await _context.SaveChangesAsync();
    }
}