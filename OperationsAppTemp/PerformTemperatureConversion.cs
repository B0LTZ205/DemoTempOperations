using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OperationsAppTemp
{
    internal class PerformTemperatureConversion
    {
        public void CelsiusToFahrenheit()
        {
            Console.WriteLine("Enter Celsius Temperature: ");
            double celsius = Convert.ToDouble(Console.ReadLine());

            double result = OperationsLibraryTemp.TemperatureConverter.CelsiusToFahrenheit(celsius);
            Console.WriteLine("Fahrenheit Temperature: " + result);
        }


        public void FahrenheitToCelsius()
        {
            Console.WriteLine("Enter Fahrentheit Temperature: ");
            double fahrenheit = Convert.ToDouble(Console.ReadLine());

            double result = OperationsLibraryTemp.TemperatureConverter.FahrenheitToCelsius(fahrenheit);
            Console.WriteLine("Celsius Temperature: " + result);

        }
    }
}

