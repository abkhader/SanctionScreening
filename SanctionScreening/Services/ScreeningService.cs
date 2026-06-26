using SanctionScreening.API.Algorithms;
using SanctionScreening.API.DTOs;
using SanctionScreening.API.Data;
using Microsoft.EntityFrameworkCore;
using SanctionScreening.API.Entities;
using Microsoft.AspNetCore.Http;

namespace SanctionScreening.API.Services;

public class ScreeningService
{
    private readonly ExactMatchAlgorithm _exact;
    private readonly FuzzyMatchAlgorithm _fuzzy;
    private readonly SanctionCacheService _cache;
    private readonly NameNormalizationService _normalizer;
    private readonly DobMatchAlgorithm _dob;
    private readonly NationalityMatchAlgorithm _nationality;
    private readonly ScreeningDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ScreeningService( SanctionCacheService cache, NameNormalizationService normalizer, ScreeningDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _cache = cache;
        _exact = new ExactMatchAlgorithm();
        _fuzzy = new FuzzyMatchAlgorithm();
        _context = context;
        _httpContextAccessor = httpContextAccessor;

        _normalizer = normalizer;
        _dob = new DobMatchAlgorithm();
        _nationality = new NationalityMatchAlgorithm();
    }

    public async Task<ScreenResponseDto> ScreenAsync(ScreenRequestDto request)
    {
        var sanctions = _cache.GetAll();
        var client = (Client)_httpContextAccessor.HttpContext!.Items["Client"]!;

        double highestScore = 0;
        string? matchedName = null;

        var normalizedInput = _normalizer.Normalize(request.FullName);

        var threshold = request.DateOfBirth == null && string.IsNullOrWhiteSpace(request.Nationality)
            ? 85
            : 75;

        double weightName = 1.0;
        double weightDob = 0.0;
        double weightNationality = 0.0;

        if (request.DateOfBirth != null)
        {
            weightName -= 0.2;
            weightDob = 0.2;
        }

        if (!string.IsNullOrWhiteSpace(request.Nationality))
        {
            weightName -= 0.1;
            weightNationality = 0.1;
        }

        foreach (var entity in sanctions)
        {
            var normalizedEntityName = _normalizer.Normalize(entity.FullName);

            double exactScore = _exact.Calculate(normalizedInput, normalizedEntityName);
            double fuzzyScore = _fuzzy.Calculate(normalizedInput, normalizedEntityName);

            double nameScore = Math.Max(exactScore, fuzzyScore);

            double dobScore = _dob.Calculate(request.DateOfBirth, entity);
            double nationalityScore = _nationality.Calculate(request.Nationality, entity);

            double finalScore =
                (nameScore * weightName) +
                (dobScore * weightDob) +
                (nationalityScore * weightNationality);

            if (finalScore > highestScore)
            {
                highestScore = finalScore;
                matchedName = entity.FullName;
            }
        }

        var history = new ScreeningHistory
        {
            RequestName = request.FullName,
            RequestDateOfBirth = request.DateOfBirth,
            RequestNationality = request.Nationality,
            MatchScore = highestScore,
            IsMatch = highestScore >= threshold, 
            MatchedSanctionName = matchedName
        };
        
        _context.ScreeningHistories.Add(history);
        await _context.SaveChangesAsync();

        return new ScreenResponseDto
        {
            IsMatch = highestScore >= threshold,
            MatchScore = highestScore,
            MatchedName = matchedName
        };
    }
    public async Task<BatchScreenResponseDto> BatchScreenAsync(BatchScreenRequestDto request)
    {
        var tasks = request.Requests.Select(r => ScreenAsync(r));

        var results = await Task.WhenAll(tasks);

        return new BatchScreenResponseDto
        {
            Results = results.ToList()
        };
    }

}