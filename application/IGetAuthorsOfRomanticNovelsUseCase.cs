using System.Collections.Generic;
using core.entity;

namespace application
{
    public interface IGetAuthorsOfRomanticNovelsUseCase
    {
        List<Autor> Execute();
    }
}
