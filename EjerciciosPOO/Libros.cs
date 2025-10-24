using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosPOO
{
   

        //4. ADMINISTRACIÓN DE UNA BIBLIOTECA.
        //Crear la clase "Libro" tiene los atributos "Titulo", "Autor", "Editorial" y "AnioPublicacion",
        //que se definen en el constructor de la clase.La clase "Biblioteca" contiene una lista de
        //objetos "Libro", que se pueden agregar mediante el método "AgregarLibro" y listar mediante
        //el método "ListarLibros". En el método, un método para buscar el libro por su nombre.
        //"Main", se muestra un menú de opciones.

        public class Libro
        {
            // Campos privados
            private string _titulo;
            private string _autor;
            private string _editorial;
            private int _anioPublicacion;

            // Constructor
            public Libro(string titulo, string autor, string editorial, int anioPublicacion)
            {
                _titulo = titulo;
                _autor = autor;
                _editorial = editorial;
                _anioPublicacion = anioPublicacion;
            }

            // Propiedad para obtener el título (sirve para buscar)
            public string Titulo
            {
                get { return _titulo; }
            }

            // Método para mostrar los datos del libro
            public void MostrarInfo()
            {
                Console.WriteLine($"Título: {_titulo}");
                Console.WriteLine($"Autor: {_autor}");
                Console.WriteLine($"Editorial: {_editorial}");
                Console.WriteLine($"Año de publicación: {_anioPublicacion}");
                Console.WriteLine("-----------------------------");
            }
        }
    }




