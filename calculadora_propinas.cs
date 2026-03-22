using System;

namespace ProyectosCSharp
{
    class CalculadoraPropinas
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Calculadora de Propinas ===");
            Console.WriteLine("-------------------------------");
            
            while (true)
            {
                Console.Write("Ingresa el total de la cuenta (o 'salir' para terminar): $");
                string input = Console.ReadLine();
                
                if (input.ToLower() == "salir")
                {
                    Console.WriteLine("¡Gracias por usar la calculadora de propinas!");
                    break;
                }
                
                if (double.TryParse(input, out double totalCuenta))
                {
                    Console.Write("Ingresa el porcentaje de propina (10, 15, 20): ");
                    string porcentajeInput = Console.ReadLine();
                    
                    if (double.TryParse(porcentajeInput, out double porcentaje))
                    {
                        double propina = totalCuenta * (porcentaje / 100);
                        double totalConPropina = totalCuenta + propina;
                        
                        Console.WriteLine("\n--- Resultados ---");
                        Console.WriteLine($"Total de la cuenta: ${totalCuenta:F2}");
                        Console.WriteLine($"Propina ({porcentaje}%): ${propina:F2}");
                        Console.WriteLine($"Total con propina: ${totalConPropina:F2}");
                        Console.WriteLine("-------------------\n");
                    }
                    else
                    {
                        Console.WriteLine("Porcentaje inválido. Intenta de nuevo.\n");
                    }
                }
                else
                {
                    Console.WriteLine("Monto inválido. Intenta de nuevo.\n");
                }
            }
        }
    }
}
