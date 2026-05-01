// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
        double saldo = 1000; 
        int opcion = 0;

        do
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Consultar saldo");
            Console.WriteLine("2. Depositar dinero");
            Console.WriteLine("3. Retirar dinero");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.WriteLine($"Saldo actual: {saldo}");
                    break;

                case 2:
                    Console.Write("Ingrese monto a depositar: ");
                    double deposito = double.Parse(Console.ReadLine());
                    saldo += deposito;
                    Console.WriteLine("Depósito realizado con éxito.");
                    break;

                case 3:
                    Console.Write("Ingrese monto a retirar: ");
                    double retiro = double.Parse(Console.ReadLine());
                    
            }
        }
    }
}

    