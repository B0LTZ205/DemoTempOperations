using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace OperationsUnitTestTemp
{
    [TestClass]
    public class TemperatureUnitTesting
    {
        [TestMethod]
        public void CelsiusTest()
        {
            //Arrange
            double celsius = 100;
            double expectedFahrenheit = 212;
            //Act
            double actualFahrenheit = OperationsLibraryTemp.TemperatureConverter.CelsiusToFahrenheit(celsius);
            //Assert
            Assert.AreEqual(expectedFahrenheit, actualFahrenheit);

        }

        [TestMethod]
        public void FahrenheitTest()
        {
            //Arrange
            double fahrenheit = 32;
            double expectedCelsius = 0;
            //Act
            double actualCelsius = OperationsLibraryTemp.TemperatureConverter.FahrenheitToCelsius(fahrenheit);
            //Assert
            Assert.AreEqual(expectedCelsius, actualCelsius);

        }
    }
}
