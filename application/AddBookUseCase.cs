using core.entity;

namespace application
{
    public class AddBookUseCase : IAddBookUseCase
    {
        private readonly ILibraryRepository _libraryRepository;

        public AddBookUseCase(ILibraryRepository libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public void Execute(Libro book)
        {
            _libraryRepository.AddBook(book);
        }
    }
}
