using System.Collections.Generic;
using core.entity;

namespace application
{
    public interface ILibraryRepository
    {
        List<Libro> GetAllBooks();
        List<Autor> GetAllAuthors();
        void AddBook(Libro libro);
    }
}
