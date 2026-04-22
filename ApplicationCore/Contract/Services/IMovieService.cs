using ApplicationCore.Models;

namespace ApplicationCore.Contract.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieCardModel>> GetHighestGrossingMoviesAsync();
        Task<MovieDetailsModel?> GetMovieDetailsAsync(int id);
        Task<PaginatedResultSet<MovieCardModel>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber);
    }
}