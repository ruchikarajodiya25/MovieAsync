using ApplicationCore.Contract.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Antra.Training.MovieMVC.ViewComponents
{
    public class GenresViewComponent : ViewComponent
    {
        private readonly IGenreRepository _genreRepository;

        public GenresViewComponent(IGenreRepository genreRepository)
        {
            _genreRepository = genreRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var genres = await _genreRepository.GetAllGenresAsync();
            return View(genres);
        }
    }
}