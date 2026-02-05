using System.Collections.Generic;
using System.Linq;
using core.entity;

namespace application
{
    public class GetColombianWritersUseCase : IGetColombianWritersUseCase
    {
        private readonly ILibraryRepository _libraryRepository;

        public GetColombianWritersUseCase(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public List<Autor> Execute()
        {
            return _libraryRepository.GetAllAuthors()
                                     .Where(autor => autor.Nacionalidad == "Colombia")
                                     .ToList();
        }
    }
}
