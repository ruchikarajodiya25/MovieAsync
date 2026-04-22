using ApplicationCore.Entities;
using ApplicationCore.Entities;

namespace ApplicationCore.Contract.Repositories
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<IEnumerable<Genre>> GetAllGenresAsync();
    }
}
