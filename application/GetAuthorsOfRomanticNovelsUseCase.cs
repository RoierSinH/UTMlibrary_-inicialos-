using System.Collections.Generic;
using System.Linq;
using core.entity;

namespace application
{
    public class GetAuthorsOfRomanticNovelsUseCase : IGetAuthorsOfRomanticNovelsUseCase
    {
        private readonly ILibraryRepository _libraryRepository;

        public GetAuthorsOfRomanticNovelsUseCase(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public List<Autor> Execute()
        {
            var romanticNovelBooks = _libraryRepository.GetAllBooks()
                                                       .Where(libro => libro.Genero == "Novela Romántica")
                                                       .ToList();

            var authorIds = romanticNovelBooks.Select(libro => libro.AutorId).Distinct().ToList();

            var allAuthors = _libraryRepository.GetAllAuthors();

            return allAuthors.Where(autor => authorIds.Contains(autor.Id)).ToList();
        }
    }
}
