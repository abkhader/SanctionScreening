using Microsoft.AspNetCore.Mvc;
using SanctionScreening.API.Services.Import;

namespace SanctionScreening.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImportController : ControllerBase
{
    private readonly OfacImportService _importService;

    public ImportController(OfacImportService importService)
    {
        _importService = importService;
    }

    [HttpPost("ofac")]
    public async Task<IActionResult> ImportOfac()
    {
        var filePath = @"C:\Users\a.khader\Downloads\OFAC.csv";

        await _importService.ImportAsync(filePath);

        return Ok("OFAC Imported Successfully");
    }
}