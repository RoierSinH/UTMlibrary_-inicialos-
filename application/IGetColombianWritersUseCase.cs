using System.Collections.Generic;
using core.entity;

namespace application
{
    public interface IGetColombianWritersUseCase
    {
        List<Autor> Execute();
    }
}
