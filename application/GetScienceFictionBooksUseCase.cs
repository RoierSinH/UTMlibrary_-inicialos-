using System.Collections.Generic;
using System.Linq;
using core.entity;

namespace application
{
    public class GetScienceFictionBooksUseCase : IGetScienceFictionBooksUseCase
    {
        private readonly ILibraryRepository _libraryRepository;

        public GetScienceFictionBooksUseCase(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public List<Libro> Execute()
        {
            return _libraryRepository.GetAllBooks()
                                     .Where(libro => libro.Genero == "Ciencia Ficción")
                                     .ToList();
        }
    }
}
