using System;
using System.Collections.Generic;

namespace core.entity
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Genero { get; set; }
        public int AutorId { get; set; }
    }
}
