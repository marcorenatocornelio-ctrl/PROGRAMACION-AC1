using System;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int pinSecreto = 1234;
            int saldoInicial = 1000;
            int intentosMaximos= 3;

            Console.WriteLine("Introduzca su PIN");
            int pinIngresado = int.Parse(Console.ReadLine());
            while (pinIngresado != pinSecreto && intentosMaximos > 0)
            {
                intentosMaximos--;
                Console.WriteLine($"PIN incorrecto. Le quedan {intentosMaximos} intentos.");

                if (intentosMaximos > 0)
                {
                    Console.WriteLine("Introduzca su PIN");
                    pinIngresado = int.Parse(Console.ReadLine());
                }
            }

            if (pinIngresado == pinSecreto)
            {
                Console.WriteLine("PIN correcto.");

                int menu = 0;
                while (menu !=5)
                {
                    Console.WriteLine("=== CAJERO AUTOMÁTICO ===");
                    Console.WriteLine("1. Consultar saldo");
                    Console.WriteLine("2. Ingresar dinero");
                    Console.WriteLine("3. Retirar dinero");
                    Console.WriteLine("4.Simular ahorro mensual");
                    Console.WriteLine("5.Salir");
                    Console.WriteLine("Seleccione una opción:");
                    menu = int.Parse(Console.ReadLine());

                    switch (menu)
                    {
                        case 1:
                            Console.WriteLine($"Su saldo es: {saldoInicial}");
                            break;

                        case 2:
                            Console.WriteLine("Ingrese la cantidad a depositar:");
                            int deposito = int.Parse(Console.ReadLine());
                            if (deposito <= 0)
                            {
                                Console.WriteLine("Error: la cantidad debe ser mayor que 0");
                            }
                            else
                            {
                                saldoInicial += deposito;
                                Console.WriteLine($"Tu saldo actual es: {saldoInicial} €");
                            }
                            break;
                        case 3:
                        Console.WriteLine("Ingrese la cantidad a retirar:");
                            int retiro = int.Parse(Console.ReadLine());
                            if (retiro <= 0)
                            {
                                Console.WriteLine("Error: la cantidad debe ser mayor que 0");
                            }
                            else if (retiro > saldoInicial)
                            {
                                Console.WriteLine("Error: saldo insuficiente");
                            }
                            else
                            {
                                saldoInicial -= retiro;
                                Console.WriteLine($"Tu saldo actual es {saldoInicial}");
                            }
                            break;
                        case 4: 
                        Console.WriteLine("¿Cuantos meses quieres simular?");
                        int meses = int.Parse(Console.ReadLine());
                        Console.WriteLine("¿Cuanta cantidad aportaras cada mes?");
                        int ahorroMensual = int.Parse(Console.ReadLine());

                        int saldoSimulado = saldoInicial;
                        for (int i = 1; i <= meses; i++)
                        {
                            saldoSimulado += ahorroMensual;
                            Console.WriteLine($"Mes {i}: {saldoSimulado}");
                        }
                        break;
                        case 5: 
                        Console.WriteLine("Saliendo del terminal");
                        break;



                    
                    
                    }
                }
            }
            else
            {
                Console.WriteLine("Tarjeta bloqueada. Contacte con su banco.");
            }
            
        }
    }
}
