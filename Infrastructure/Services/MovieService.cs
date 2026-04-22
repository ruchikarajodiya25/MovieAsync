using ApplicationCore.Contract.Repositories;
using ApplicationCore.Contract.Services;
using ApplicationCore.Models;

namespace Infrastructure.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;

        public MovieService(IMovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }

        public async Task<IEnumerable<MovieCardModel>> GetHighestGrossingMoviesAsync()
        {
            var movies = await _movieRepository.GetHighestGrossingMoviesAsync();

            return movies.Select(m => new MovieCardModel
            {
                Id = m.Id,
                Title = m.Title,
                PosterUrl = m.PosterUrl,
                Rating = m.Rating
            });
        }

        public async Task<MovieDetailsModel?> GetMovieDetailsAsync(int id)
        {
            return await _movieRepository.GetMovieDetailsAsync(id);
        }

        public async Task<PaginatedResultSet<MovieCardModel>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber)
        {
            return await _movieRepository.GetMoviesByGenreAsync(genreId, pageSize, pageNumber);
        }
    }
}
