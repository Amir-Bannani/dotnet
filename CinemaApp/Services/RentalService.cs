using CinemaApp.Data;
using CinemaApp.Models;

namespace CinemaApp.Services;

public class RentalService
{
    private readonly ApplicationDbContext _catalogDb;
    private readonly RentalDbContext _rentalDb;

    public RentalService(ApplicationDbContext catalogDb, RentalDbContext rentalDb)
    {
        _catalogDb = catalogDb;
        _rentalDb = rentalDb;
    }

    public async Task<(bool Success, string? Error)> RentMovieAsync(int movieId, int customerId)
    {
        var movie = await _catalogDb.Movies.FindAsync(movieId);
        if (movie == null) return (false, "Film introuvable.");
        if (!movie.IsAvailable) return (false, "Ce film est déjà loué.");

        var customerExists = await _rentalDb.Customers.FindAsync(customerId) != null;
        if (!customerExists) return (false, "Client introuvable.");

        // 1. Mise à jour du catalogue (base 1)
        movie.IsAvailable = false;
        await _catalogDb.SaveChangesAsync();

        // 2. Enregistrement de la location (base 2) avec compensation en cas d'échec
        try
        {
            _rentalDb.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rentalDb.SaveChangesAsync();
            return (true, null);
        }
        catch
        {
            movie.IsAvailable = true;
            await _catalogDb.SaveChangesAsync();
            return (false, "Erreur lors de l'enregistrement de la location. Opération annulée.");
        }
    }
}
