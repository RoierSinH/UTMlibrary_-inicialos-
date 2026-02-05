using System.Collections.Generic;
using core.entity;

namespace application
{
    public interface IGetBooksByOctavioPazUseCase
    {
        List<Libro> Execute();
    }
}
