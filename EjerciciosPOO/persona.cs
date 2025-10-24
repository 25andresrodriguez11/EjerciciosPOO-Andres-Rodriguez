using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosPOO
{
    internal class persona
    {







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


        public string _nombre { get; set; }
        public int _edad { get; set; }
        public string _genero { get; set; }
        public int _telefono { get; set; }

        public persona ( string nombre, int edad, string genero)
        {
                _nombre = nombre;
                _edad = edad;
                _genero = genero;
               

        }
        public class personaLista
        {
            public List<persona> listaPersonas = new List<persona>();


            public void editarInformacion()
            {
                Console.WriteLine("ingrese el nombre de la persona a editar:");
                string nombreBuscar = Console.ReadLine();
                persona personaEncontrada = listaPersonas.Find(p => p._nombre == nombreBuscar);

                if (personaEncontrada != null)
                {
                    Console.WriteLine("Ingrese el nuevo nombre:");
                    string nuevoNombre = Console.ReadLine();
                    Console.WriteLine("ingrese la nueva edad:");
                    int nuevaEdad = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingrese el nuevo genero:");
                    string nuevoGenero = Console.ReadLine();


                    personaEncontrada._nombre = nuevoNombre;
                    personaEncontrada._edad = nuevaEdad;
                    personaEncontrada._genero = nuevoGenero;
                    Console.WriteLine("informacion de persona actualizada");
                }

                else
                {
                    Console.WriteLine("No se ha encontrado a la persona que quieres buscar: ");
                }
            }

            public void mostrarInformacion()
            {
                foreach (var personas in listaPersonas)
                {
                    Console.WriteLine($"nombre {personas._nombre} edad {personas._edad} sexo {personas._genero}");
                }
            }

            public void nuevasPersonas()
            {
                Console.WriteLine("ingrese el nombre de la persona: ");
                string nombre = Console.ReadLine();
                Console.WriteLine("ingrese la edad de la persona: ");
                int edad = int.Parse(Console.ReadLine());
                Console.WriteLine("ingrese el genero de la persona: ");
                string genero = Console.ReadLine();



                persona nuevaPersona = new persona(nombre, edad, genero);
                listaPersonas.Add(nuevaPersona);

            }

            public void calcularEdadEnDias()
            {
                Console.WriteLine("ingrese el nombre de la persona para calcular su edad en dias:");
                string nombreBuscar = Console.ReadLine();
                persona personaEncontrada = listaPersonas.Find(p => p._nombre == nombreBuscar);
                if (personaEncontrada != null)
                {
                    int edadEnDias = personaEncontrada._edad * 365;
                    Console.WriteLine($"La edad de {personaEncontrada._nombre} en días es: {edadEnDias} días.");
                }
                else
                {
                    Console.WriteLine("No se ha encontrado a la persona que quieres buscar: ");
                }
            }
        }
    }
}
