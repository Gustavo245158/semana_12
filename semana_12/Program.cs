using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace semana_12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;
            estudiantes e = new estudiantes();

            do
            {
                Console.WriteLine("Bienvenidos al sistema de registro de edades\n");
                Console.WriteLine("****** Menú de opciones ******");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar ");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Ordenar");
                Console.WriteLine("0. Salir\n");

                int opc;// opc = opcion 

                while (true)
                {
                    Console.WriteLine("Ingrese una opcion");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4) // si opc es menor a 0 o mayor a cuatro no procede el codigo 
                        break;
                    else Console.WriteLine("Ingrese una opción valida!!!!! \n");

                }
                switch (opc)
                {
                    case 0: return;
                    case 1: e.registrar();  break;
                    case 2: e.mostrar();  break;
                    case 3: e.eliminar(); break; 
                    case 4: e.ordenar();break;
                }

                while (true)
                {
                    Console.WriteLine("\n ¿Desea continuar? (S/N)");
                    conti = Console.ReadLine();Console.Clear();
                    if (conti == "s" || conti == "n") break;
                    else Console.WriteLine("Ingrese unicamente 'S' o 'N'\n");

                }

            } while (conti == "s");
        }
    }
}
