using System.Text.Json;
using CinemaApp.Models;

namespace CinemaApp.Services;

public class ReviewService
{
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "reviews.json");

    private async Task<List<Review>> LoadAllAsync()
    {
        if (!File.Exists(_filePath)) return new List<Review>();
        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<Review>>(json) ?? new List<Review>();
    }

    public async Task<List<Review>> GetByMovieIdAsync(int movieId)
    {
        var all = await LoadAllAsync();
        return all.Where(r => r.MovieId == movieId)
                  .OrderByDescending(r => r.CreatedAt)
                  .ToList();
    }

    public async Task AddReviewAsync(Review review)
    {
        var all = await LoadAllAsync();
        all.Add(review);
        await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(all));
    }

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var reviews = await GetByMovieIdAsync(movieId);
        return reviews.Count == 0 ? 0 : Math.Round(reviews.Average(r => r.Rating), 1);
    }
}
