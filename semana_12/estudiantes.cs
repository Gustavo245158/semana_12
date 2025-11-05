using System;
using System.Diagnostics.Eventing.Reader;
using System.IO;

namespace semana_12
{
    internal class estudiantes
    {
        byte[] edades = new byte[0]; // byte almacena valores de 0 hasta 255
        int pos = 0;

        public void registrar()
        {
            byte ed; 

            while (true)
            {
                Console.WriteLine("Ingrese una edad: ");
                if (byte.TryParse(Console.ReadLine(), out ed) && ed >= 14 && ed <= 120) // si ed es menor a 14 o mayor a 120 no procede el codigo 
                    break;
                else Console.WriteLine("Ingrese una edad valida!!!!! \n");
            }

            Array.Resize(ref edades,edades.Length+1); // Array aumenta o disminuye los arreglos 

            edades[pos] = ed;
            pos++;
            Console.WriteLine("\n Edad registrada con exito!!!");
        }

        public void mostrar()
        {
            Console.WriteLine();
            Console.Write("POS\tEDAD\n");
            for (int i = 0; i < edades.Length; i++) 
            {
                Console.WriteLine( i + "\t" + edades[i]);
            } 
        }
        public void eliminar()
        {
            Console.WriteLine("\n Ingrese la edad a eliminar: ");
            byte eli = byte.Parse(Console.ReadLine());

            int indice = -1;
            for(int i = 0;i < edades.Length; i++)
            {
                if (edades[i] == eli)
                    indice = i;
                  
            }   
            if (indice != -1)
            {
                for(int j= indice; j < edades.Length; j++)
                    edades[j] = edades[j + 1];
                Array.Resize(ref edades, edades.Length - 1);
                pos--;
                Console.WriteLine("\n Eliminado Correctamente.");
            }
            else Console.WriteLine("\n No se puede eliminar porque no existe.");
        }

        public void ordenar()
        {
            for (int i = 0; i < edades.Length-1; i++)
            {
                for (int j = 0; j < edades.Length-1-i; j++)
                {
                    if (edades[j] < edades[j + 1]) // < se ordena descendentemente y si cambiamos > se comvierte ascendentemente
                    {
                        byte temp = edades[j];
                        edades[j] = edades[j + 1];
                        edades[j+1] = temp ;
                    }
                }
            }
            Console.WriteLine("\n Se ordeno correctamente descendentemente.");
        }   
    }
}
