using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Biblioteca
{
    public class Cajero
    {
        double saldo = 1000;

        public double consultar()
        {
            return saldo;
        }

        public void depositar(double monto)
        {
            while (true)
            {
                Console.Write("\nIngrese el monto a depositar: ");
                string en = Console.ReadLine();


                try
                {
                    monto = Convert.ToDouble(monto);
                    if (monto > 0)
                    {
                        saldo += monto;
                        Console.WriteLine("Deposito exitoso. ");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Error. Tiene que ser un deposito mayor a 0\n");
                        continue;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error. Tiene que ser un monto valido\n");
                    continue;
                }
            }
        }
        public void retirar(double monto)
        {
            while (true)
            {
                Console.Write("\nIngrese el monto a retirar: ");
                string en = Console.ReadLine();


                try
                {
                    monto = Convert.ToDouble(en);
                    if (monto <= saldo)
                    {
                        saldo -= monto;
                        Console.WriteLine("Retiro exitoso. ");
                        break;
                    }
                    else if (monto < 0)
                    {
                        Console.WriteLine("Error. Tiene que ser un retiro mayot a 0. \n");
                        continue;
                    }
                    else
                    {
                        Console.WriteLine("Error. Saldo insuficiente\n");
                        continue;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Error. Tiene que ser un monto valido\n");
                    continue;
                }
            }

        }
    }
}
