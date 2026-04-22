using ApplicationCore.Entities;
using ApplicationCore.Models;

namespace ApplicationCore.Contract.Repositories
{
    public interface IMovieRepository : IRepository<Movie>
    {
        
        Task<IEnumerable<Movie>> GetHighestGrossingMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<MovieDetailsModel?> GetMovieDetailsAsync(int id);
        Task<PaginatedResultSet<MovieCardModel>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber);
    }
}
