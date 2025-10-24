using EjerciciosPOO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosPOO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ejercicio 1
            //Un estudiante realiza un préstamo a un plazo de 5 años, donde la tasa fija de interés es 
            //del 5 % anual, se debe solicitar el monto del préstamo y se desea calcular la siguiente
            //información.
            //• Cuanto dinero se ha pagado de intereses en un año.  
            //• Cuanto dinero se ha pagado de intereses en el tercer trimestre del año.
            //• Cuanto dinero se ha pagado de intereses en el primer mes.
            //• Cuanto dinero se paga en total del préstamo solicitado incluyendo intereses.

            //Console.WriteLine("Ingrese el monto del préstamo:");
            //double monto = Convert.ToDouble(Console.ReadLine());


            //double tasaAnual = 0.05;
            //int plazoAños = 5;

            //double interesAnual = monto * tasaAnual;
            //double interesTrimestre = interesAnual / 4;
            //double interesMensual = interesAnual / 12;
            //double totalIntereses = interesAnual * plazoAños;
            //double totalPago = monto + totalIntereses;

            //Console.WriteLine("\n===== RESULTADOS =====");
            //Console.WriteLine($"Monto del préstamo: ${monto:N2}");
            //Console.WriteLine($"Interés anual: ${interesAnual:N2}");
            //Console.WriteLine($"Interés en el tercer trimestre: ${interesTrimestre:N2}");
            //Console.WriteLine($"Interés en el primer mes: ${interesMensual:N2}");
            //Console.WriteLine($"Total de intereses pagados en {plazoAños} años: ${totalIntereses:N2}");
            //Console.WriteLine($"Total a pagar al final del préstamo: ${totalPago:N2}");

            //Console.WriteLine("\nPresione una tecla para salir...");
            //Console.ReadKey();









            //Ejercicio 2
            //Desarrollar un algoritmo que permita generar la colilla de pago de los empleados de una 
            //empresa.La colilla debe mostrar: 
            //● El Salario del Empleado  
            //● El Valor de Ahorro mensual programado. 
            //● La suma a deducir por aporte a la Salud(EPS) 12,5 %
            //● La suma a deducir por aporte al Fondo de Pensiones  16 %
            //● Total a Recibir
            //● Toda la información que debe proveer el usuario del programa es el  Salario del
            //Empleado y el Valor de Ahorro mensual programado. El programa debe calcular y
            //devolver el resto de los datos.4

            //Console.WriteLine("====FACTURA DE PAGO EMPLEADO====");
            //Console.WriteLine("Ingrese el salario del empleado:");
            //double salario = Convert.ToDouble(Console.ReadLine());

            //Console.WriteLine("Ingrse el valor del ahorro mensual programado: ");
            //double ahorroMensual = Convert.ToDouble(Console.ReadLine());

            //double deduccionSalud = salario * 0.125;
            //double deduccionPension = salario * 0.16;
            //double totalDeducciones = deduccionSalud + deduccionPension + ahorroMensual;
            //double totalRecibir = salario - totalDeducciones;

            //Console.WriteLine("\n===== FACTURA DE PAGO =====");
            //Console.WriteLine($"Salario del Empleado: ${salario:N2}");
            //Console.WriteLine($"Valor de Ahorro Mensual Programado: ${ahorroMensual:N2}");
            //Console.WriteLine($"Deducción por Aporte a la Salud (EPS) 12.5%: ${deduccionSalud:N2}");
            //Console.WriteLine($"Deducción por Aporte al Fondo de Pensiones 16%: ${deduccionPension:N2}");
            //Console.WriteLine($"Total a Recibir: ${totalRecibir:N2}");







            //3.PROGRAMA AGENDA
            //crearé una clase llamada "Persona" con las propiedades "Nombre", "Edad" y "Género (el 
            //usuario deberá seleccionar
            //F o M) telefono". También crearé un constructor para la clase "Persona" y  métodos: para 
            //editar la información del usuario, agregar un nuevo usuario, imprimir los detalles de la
            //persona y otro para calcular la edad en días.El programa solicitará al usuario que ingrese los
            //detalles de la persona y luego le permitirá elegir entre dos opciones: imprimir los detalles de
            //la persona o calcular la edad en días. 
            //solicita al usuario que ingrese los detalles de la persona(nombre, edad y género) y luego
            //crea un objeto "Persona" con esos detalles.Luego, le presenta al usuario un menú de
            //opciones que le permite imprimir los detalles de la persona, calcular la edad en días o salir
            //del programa.Si el usuario selecciona la opción de imprimir detalles de la persona, el
            //programa llama al método "ImprimirDetalles" de la clase "Persona", que imprime los
            //detalles de la persona en la consola. Si el usuario selecciona la opción de calcular edad en
            //días, el programa llama al método "CalcularEdadEnDias" de la clase "Persona", que calcula la
            //edad en días y la imprime en la consola.

            //persona.personaLista personaCrud = new persona.personaLista();
            //bool continuar = true;

            //while (true)
            //{
            //    Console.WriteLine("\nSeleccione una opción:");
            //    Console.WriteLine("1. Agregar nueva persona");  
            //    Console.WriteLine("2. Editar información de persona");
            //    Console.WriteLine("3. Mostrar información de personas");
            //    Console.WriteLine("4. calcular la edad en días de una persona");
            //    Console.WriteLine("5. Salir");

            //    int opcion = int.Parse(Console.ReadLine());

            //    switch (opcion)
            //    {
            //        case 1:
            //            personaCrud.nuevasPersonas();
            //            break;
            //        case 2:
            //            personaCrud.editarInformacion();
            //            break;
            //        case 3:
            //            personaCrud.mostrarInformacion();
            //            break;
            //        case 4:
            //            personaCrud.calcularEdadEnDias();
            //            break;
            //        case 5: 
            //            continuar = false;
            //            break;

            //    }

            //}
            // 4.ADMINISTRACIÓN DE UNA BIBLIOTECA.
            //Crear la clase "Libro" tiene los atributos "Titulo", "Autor", "Editorial" y "AnioPublicacion", 
            //que se definen en el constructor de la clase.La clase "Biblioteca" contiene una lista de
            //objetos "Libro", que se pueden agregar mediante el método "AgregarLibro" y listar mediante
            //el método "ListarLibros".En el método, un método para buscar el libro por su nombre. 
            //"Main", se muestra un menú de opciones.

            Biblioteca miBiblioteca = new Biblioteca(); // Creamos una biblioteca vacía
            int opcion = 0;

            do
            {
                Console.WriteLine("===== MENÚ BIBLIOTECA =====");
                Console.WriteLine("1. Agregar libro");
                Console.WriteLine("2. Listar libros");
                Console.WriteLine("3. Buscar libro por título");
                Console.WriteLine("4. Salir");
                Console.Write("Elija una opción: ");

                // Intentamos leer un número del usuario
                int.TryParse(Console.ReadLine(), out opcion);

                if (opcion == 1)
                {
                    Console.Write("\nIngrese el título: ");
                    string titulo = Console.ReadLine();

                    Console.Write("Ingrese el autor: ");
                    string autor = Console.ReadLine();

                    Console.Write("Ingrese la editorial: ");
                    string editorial = Console.ReadLine();

                    Console.Write("Ingrese el año de publicación: ");
                    int anio = int.Parse(Console.ReadLine());

                    // Creamos un nuevo libro con los datos
                    Libro nuevoLibro = new Libro(titulo, autor, editorial, anio);

                    // Lo agregamos a la biblioteca
                    miBiblioteca.AgregarLibro(nuevoLibro);
                }
                else if (opcion == 2)
                {
                    miBiblioteca.ListarLibros();
                }
                else if (opcion == 3)
                {
                    Console.Write("\nIngrese el título del libro a buscar: ");
                    string tituloBuscar = Console.ReadLine();
                    miBiblioteca.BuscarLibro(tituloBuscar);
                }
                else if (opcion == 4)
                {
                    Console.WriteLine("\n👋 Saliendo del programa...");
                }
                else
                {
                    Console.WriteLine("\n⚠️ Opción no válida.\n");
                }

            } while (opcion != 4);
        }
    }
}