using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    using System;

    class Animal
    {
        public string Nombre { get; set; }
        public int Edad { get; set; }

        public void MostrarInfo()
        {
            Console.WriteLine($"Soy un animal llamado {Nombre}, tengo {Edad} años.");
        }
    }

    class Perro : Animal
    {
        public void DatoParticular()
        {
            Console.WriteLine("Dato: Los perros son conocidos por su lealtad.");
        }
    }

    class Gato : Animal
    {
        public void DatoParticular()
        {
            Console.WriteLine("Dato: Los gatos disfrutan dormir muchas horas al día.");
        }
    }

    class Ave : Animal
    {
        public void DatoParticular()
        {
            Console.WriteLine("Dato: Muchas aves pueden volar grandes distancias.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Perro perro = new Perro { Nombre = "Firulais", Edad = 5 };
            Gato gato = new Gato { Nombre = "Chihiro", Edad = 3 };
            Ave ave = new Ave { Nombre = "Piolín", Edad = 2 };

            perro.MostrarInfo();
            perro.DatoParticular();

            Console.WriteLine();

            gato.MostrarInfo();
            gato.DatoParticular();

            Console.WriteLine();

            ave.MostrarInfo();
            ave.DatoParticular();
        }
    }
    
}
