using ApplicationCore.Contract.Repositories;
using ApplicationCore.Entities;
using ApplicationCore.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository
{
    public class MovieRepository : BaseRepository<Movie>, IMovieRepository
    {
        public MovieRepository(MovieShopDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<IEnumerable<Movie>> GetHighestGrossingMoviesAsync()
        {
            return await _dbContext.Movies
                .OrderByDescending(m => m.Revenue)
                .Take(30)
                .ToListAsync();
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _dbContext.Movies
                .Include(m => m.MovieGenres)
                    .ThenInclude(mg => mg.Genre)
                .Include(m => m.Trailers)
                .Include(m => m.MovieCasts)
                    .ThenInclude(mc => mc.Cast)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<MovieDetailsModel?> GetMovieDetailsAsync(int id)
        {
            var movie = await GetMovieByIdAsync(id);

            if (movie == null) return null;

            return new MovieDetailsModel
            {
                Id = movie.Id,
                Title = movie.Title,
                Overview = movie.Overview,
                PosterUrl = movie.PosterUrl,
                BackdropUrl = movie.BackdropUrl,
                Rating = movie.Rating,
                Price = movie.Price,
                RunTime = movie.RunTime,
                ReleaseDate = movie.ReleaseDate,
                Revenue = movie.Revenue,
                Genres = movie.MovieGenres.Select(mg => new GenreModel
                {
                    Id = mg.Genre.Id,
                    Name = mg.Genre.Name
                }).ToList(),
                Trailers = movie.Trailers.Select(t => new TrailerModel
                {
                    Id = t.Id,
                    Name = t.Name,
                    TrailerUrl = t.TrailerUrl
                }).ToList(),
                Casts = movie.MovieCasts.Select(mc => new CastModel
                {
                    Id = mc.Cast.Id,
                    Name = mc.Cast.Name,
                    Character = mc.Character,
                    ProfilePath = mc.Cast.ProfilePath
                }).ToList()
            };
        }

        public async Task<PaginatedResultSet<MovieCardModel>> GetMoviesByGenreAsync(int genreId, int pageSize, int pageNumber)
        {
            var query = _dbContext.MovieGenres
                .Where(mg => mg.GenreId == genreId)
                .Select(mg => mg.Movie);

            var totalCount = await query.CountAsync();

            var movies = await query
                .OrderBy(m => m.Title)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new MovieCardModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    PosterUrl = m.PosterUrl,
                    Rating = m.Rating
                })
                .ToListAsync();

            return new PaginatedResultSet<MovieCardModel>
            {
                Data = movies,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
