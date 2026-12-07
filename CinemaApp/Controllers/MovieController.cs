using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Models.ViewModels;
using CinemaApp.Services;

namespace CinemaApp.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _rentalDb;
    private readonly RentalService _rentalService;
    private readonly ReviewService _reviewService;

    public MovieController(
        ApplicationDbContext db,
        RentalDbContext rentalDb,
        RentalService rentalService,
        ReviewService reviewService)
    {
        _db = db;
        _rentalDb = rentalDb;
        _rentalService = rentalService;
        _reviewService = reviewService;
    }

    public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
    {
        var query = _db.Movies.Include(m => m.Genre).AsNoTracking();

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(m => m.Name),
            "genre" => query.OrderBy(m => m.Genre!.Name),
            "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
            _ => query.OrderBy(m => m.Name)
        };

        int totalItems = await query.CountAsync();
        int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var movies = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewBag.SortOrder = sortOrder;
        ViewBag.Page = page;
        ViewBag.TotalPages = totalPages;

        return View(movies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies.Include(m => m.Genre).AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Customers = await _rentalDb.Customers.AsNoTracking().ToListAsync(),
            Reviews = await _reviewService.GetByMovieIdAsync(id),
            AverageRating = await _reviewService.GetAverageRatingAsync(id)
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var (success, error) = await _rentalService.RentMovieAsync(movieId, customerId);
        if (!success)
        {
            TempData["Error"] = error;
        }
        return RedirectToAction(nameof(Details), new { id = movieId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(int movieId, int rating, string comment, string? tags, bool isSpoiler, string? language)
    {
        var review = new Review
        {
            MovieId = movieId,
            Rating = rating,
            Comment = comment,
            Tags = string.IsNullOrWhiteSpace(tags)
                ? new List<string>()
                : tags.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
            IsSpoiler = isSpoiler ? true : null,
            Language = string.IsNullOrWhiteSpace(language) ? null : language
        };

        await _reviewService.AddReviewAsync(review);
        return RedirectToAction(nameof(Details), new { id = movieId });
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name", movie.GenreId);
            return View(movie);
        }

        movie.IsAvailable = true;
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie == null) return NotFound();

        ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name", movie.GenreId);
        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId,IsAvailable")] Movie movie)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.GenreId = new SelectList(await _db.Genres.AsNoTracking().ToListAsync(), "Id", "Name", movie.GenreId);
            return View(movie);
        }

        _db.Update(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _db.Movies.Include(m => m.Genre).AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        return movie == null ? NotFound() : View(movie);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var movie = await _db.Movies.FindAsync(id);
        if (movie != null)
        {
            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
