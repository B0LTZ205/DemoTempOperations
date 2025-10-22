using System;

namespace OperationsAppTemp
{
    internal class TemperatureApp
    {
        static void Main(string[] args)
        {
            var operation = new PerformTemperatureConversion();

            while (true)
            {
                Console.WriteLine("Select conversion:");
                Console.WriteLine("  C - Celsius to Fahrenheit");
                Console.WriteLine("  F - Fahrenheit to Celsius");
                Console.WriteLine("  Q - Quit");
                Console.Write("Choice: ");

                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("No choice entered. Try again.");
                    continue;
                }

                char choice = char.ToUpperInvariant(input.Trim()[0]);

                if (choice == 'Q')
                    break;

                switch (choice)
                {
                    case 'C':
                        operation.CelsiusToFahrenheit();
                        break;

                    case 'F':
                        operation.FahrenheitToCelsius();
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Enter 'C', 'F', or 'Q'.");
                        break;
                }

                Console.WriteLine(); // spacing between operations
            }

            Console.WriteLine("Exiting. Press Enter to close.");
            Console.ReadLine();
        }
    }
}
