using System.Collections.Generic;
using core.entity;

namespace application
{
    public interface IGetScienceFictionBooksUseCase
    {
        List<Libro> Execute();
    }
}
