using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosPOO
{
    public class Biblioteca
    {
        // Lista privada de libros
        private List<Libro> _libros;

        // Constructor
        public Biblioteca()
        {
            _libros = new List<Libro>();
        }

        // Método para agregar un libro
        public void AgregarLibro(Libro libro)
        {
            _libros.Add(libro);
            Console.WriteLine("\n✅ Libro agregado correctamente.\n");
        }

        // Método para listar todos los libros
        public void ListarLibros()
        {
            if (_libros.Count == 0)
            {
                Console.WriteLine("\n⚠️ No hay libros en la biblioteca.\n");
                return;
            }

            Console.WriteLine("\n📚 Lista de libros:\n");
            foreach (var libro in _libros)
            {
                libro.MostrarInfo();
            }
        }

        // Método para buscar un libro por título
        public void BuscarLibro(string titulo)
        {
            bool encontrado = false;

            foreach (var libro in _libros)
            {
                if (libro.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\n📖 Libro encontrado:\n");
                    libro.MostrarInfo();
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine($"\n❌ No se encontró un libro con el título '{titulo}'.\n");
            }
        }
    }
}

