using System.Collections.Generic;
using System.Linq;
using application;
using core.entity;

namespace infrastructure
{
    public class LibraryRepository : ILibraryRepository
    {
        private static List<Libro> _libros;
        private static List<Autor> _autores;
        private static int _nextBookId = 11; // Starting ID for new books
        private static int _nextAuthorId = 8; // Starting ID for new authors

        public LibraryRepository()
        {
            if (_autores == null)
            {
                _autores = new List<Autor>
                {
                    new Autor { Id = 1, Nombre = "Octavio Paz", Nacionalidad = "Mexico" },
                    new Autor { Id = 2, Nombre = "Frank Herbert", Nacionalidad = "USA" },
                    new Autor { Id = 3, Nombre = "Isaac Asimov", Nacionalidad = "Russia" },
                    new Autor { Id = 4, Nombre = "Jane Austen", Nacionalidad = "UK" },
                    new Autor { Id = 5, Nombre = "Gabriel García Márquez", Nacionalidad = "Colombia" },
                    new Autor { Id = 6, Nombre = "Laura Esquivel", Nacionalidad = "Mexico" },
                    new Autor { Id = 7, Nombre = "Stephen King", Nacionalidad = "USA" }
                };
            }

            if (_libros == null)
            {
                _libros = new List<Libro>
                {
                    new Libro { Id = 1, Titulo = "El Laberinto de la Soledad", Genero = "Ensayo", AutorId = 1 },
                    new Libro { Id = 2, Titulo = "Piedra de Sol", Genero = "Poesía", AutorId = 1 },
                    new Libro { Id = 3, Titulo = "Dune", Genero = "Ciencia Ficción", AutorId = 2 },
                    new Libro { Id = 4, Titulo = "Fundación", Genero = "Ciencia Ficción", AutorId = 3 },
                    new Libro { Id = 5, Titulo = "Yo, Robot", Genero = "Ciencia Ficción", AutorId = 3 },
                    new Libro { Id = 6, Titulo = "Orgullo y Prejuicio", Genero = "Novela Romántica", AutorId = 4 },
                    new Libro { Id = 7, Titulo = "Sentido y Sensibilidad", Genero = "Novela Romántica", AutorId = 4 },
                    new Libro { Id = 8, Titulo = "Cien Años de Soledad", Genero = "Realismo Mágico", AutorId = 5 },
                    new Libro { Id = 9, Titulo = "El Amor en los Tiempos del Cólera", Genero = "Novela Romántica", AutorId = 5 },
                    new Libro { Id = 10, Titulo = "Como Agua para Chocolate", Genero = "Novela Romántica", AutorId = 6 }
                };
            }
        }

        public List<Libro> GetAllBooks()
        {
            return _libros;
        }

        public List<Autor> GetAllAuthors()
        {
            return _autores;
        }

        public void AddBook(Libro libro)
        {
            if (libro.Id == 0) // Assign a new ID if not already set
            {
                libro.Id = _nextBookId++;
            }
            _libros.Add(libro);
        }
    }
}
