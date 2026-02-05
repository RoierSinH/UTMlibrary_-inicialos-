using System.Collections.Generic;
using System.Linq;
using core.entity;

namespace application
{
    public class GetBooksByOctavioPazUseCase : IGetBooksByOctavioPazUseCase
    {
        private readonly ILibraryRepository _libraryRepository;

        public GetBooksByOctavioPazUseCase(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public List<Libro> Execute()
        {
            var octavioPaz = _libraryRepository.GetAllAuthors()
                                               .FirstOrDefault(a => a.Nombre == "Octavio Paz");

            if (octavioPaz == null)
            {
                return new List<Libro>();
            }

            return _libraryRepository.GetAllBooks()
                                     .Where(libro => libro.AutorId == octavioPaz.Id)
                                     .ToList();
        }
    }
}
