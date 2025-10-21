using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Biblioteca;

namespace SEMANA10
{
    internal class Program
    {
        static void Main(string[] args)
        {
      
                Cajero c = new Cajero();
                int opc;
                string conti;
            do 
            {

                Console.WriteLine("BIENVENIDO AL SISTEMA DE CAJEROS");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar Dinero ");
                Console.WriteLine("3. Retirar dinero");
                Console.WriteLine("4. Salir\n");

                do
                {
                    Console.Write("Ingrese una opcion: ");
                    opc = int.Parse(Console.ReadLine());
                    if (opc < 0 || opc > 4)
                        Console.WriteLine("Opcion no valida. Ingrese nuevamente\n");

                } while (opc < 0 || opc > 4);

                switch (opc)
                {
                    case 1:
                        Console.WriteLine("Saldo disponible: " + c.consultar());
                        break;
                    case 2:
                        c.depositar(0);
                        break;
                    case 3:
                        c.retirar(0);
                        break;
                    case 4: return;
                }
                while (true) 
                {
                    Console.WriteLine("\n¿Desea continuar?(s/n): ");

                    conti = Console.ReadLine();

                    if (conti != "s" & conti != "n")
                    {
                        Console.WriteLine("Error. solo se permite ´s´ o ´n´. ");

                    }
                    else break;
                }
                Console.Clear();

            } while (conti == "s");
            
        }
    }
}
