using System;
using System.Collections.Generic;
using core.entity;
using application;
using infrastructure;

namespace examen
{
    class Program
    {
        static void Main(string[] args)
        {
            ILibraryRepository repo = new LibraryRepository();

            var getSciFi = new GetScienceFictionBooksUseCase(repo);
            var getOctavio = new GetBooksByOctavioPazUseCase(repo);
            var getColombian = new GetColombianWritersUseCase(repo);
            var getRomanticAuthors = new GetAuthorsOfRomanticNovelsUseCase(repo);
            var addBook = new AddBookUseCase(repo);

            bool running = true;
            while (running)
            {
                Console.Clear();
                Console.WriteLine("--- MENÚ DE LA BIBLIOTECA ---");
                Console.WriteLine("1. Ver libros de Ciencia Ficción");
                Console.WriteLine("2. Ver libros de Octavio Paz");
                Console.WriteLine("3. Ver escritores Colombianos");
                Console.WriteLine("4. Ver autores de Novela Romántica");
                Console.WriteLine("5. Agregar un nuevo libro");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                string choice = Console.ReadLine();

                Console.Clear(); // Clear before showing results for selected option

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("--- Libros de Ciencia Ficción ---");
                        foreach (var libro in getSciFi.Execute())
                        {
                            Console.WriteLine($"- {libro.Titulo} (Género: {libro.Genero}, Autor ID: {libro.AutorId})");
                        }
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "2":
                        Console.WriteLine("--- Libros de Octavio Paz ---");
                        foreach (var libro in getOctavio.Execute())
                        {
                            Console.WriteLine($"- {libro.Titulo} (Género: {libro.Genero}, Autor ID: {libro.AutorId})");
                        }
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.WriteLine("--- Escritores Colombianos ---");
                        foreach (var autor in getColombian.Execute())
                        {
                            Console.WriteLine($"- [{autor.Id}] - {autor.Nombre}");
                        }
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.WriteLine("--- Autores de Novela Romántica ---");
                        foreach (var autor in getRomanticAuthors.Execute())
                        {
                            Console.WriteLine($"- [{autor.Id}] - {autor.Nombre}");
                        }
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "5":
                        Console.WriteLine("--- Agregar Nuevo Libro ---");
                        Console.Write("Título: ");
                        string titulo = Console.ReadLine();
                        Console.Write("Género: ");
                        string genero = Console.ReadLine();
                        Console.WriteLine("\n--- Autores disponibles ---");
                        foreach (var autor in repo.GetAllAuthors())
                        {
                            Console.WriteLine($"[{autor.Id}] - {autor.Nombre}");
                        }
                        Console.WriteLine("---------------------------\n");
                        Console.Write("ID de Autor: ");
                        int autorId;
                        while (!int.TryParse(Console.ReadLine(), out autorId))
                        {
                            Console.Write("ID de Autor inválido. Por favor, ingrese un número: ");
                        }

                        var nuevoLibro = new Libro { Titulo = titulo, Genero = genero, AutorId = autorId };
                        addBook.Execute(nuevoLibro);
                        Console.WriteLine("Libro agregado correctamente.");
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Saliendo del programa. ¡Hasta luego!");
                        Console.WriteLine("\nPresione cualquier tecla para salir...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        Console.WriteLine("\nPresione cualquier tecla para continuar...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}