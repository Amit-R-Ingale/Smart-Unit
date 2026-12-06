
using System;

namespace smart_unit
{
    public class TemperatureConverter
    {
        public static void Temperature()
        {
            int userOption;
            double value;
            double result;

            Console.WriteLine("============ Temperature Conversion ============");
            Console.WriteLine("1. Celsius to Fahrenheit");
            Console.WriteLine("2. Fahrenheit to Celsius");
            Console.WriteLine("3. Celsius to Kelvin");
            Console.WriteLine("4. Kelvin to Celsius");
            Console.WriteLine();

            userOption = InputValidator.GetMenuChoice(
                "Select your option for converting the value: ");

            switch (userOption)
            {
                case 1:
                    Console.WriteLine("------------ Celsius to Fahrenheit ------------");
                    value = InputValidator.Calculate(
                        "Enter a Celsius value you want to convert into Fahrenheit: ");

                    result = (value * 9 / 5) + 32;
                    Console.WriteLine($"Fahrenheit: {result:F2}");
                    break;

                case 2:
                    Console.WriteLine("------------ Fahrenheit to Celsius ------------");
                    value = InputValidator.Calculate(
                        "Enter a Fahrenheit value you want to convert into Celsius: ");

                    result = (value - 32) * (5.0 / 9.0);
                    Console.WriteLine($"Celsius: {result:F2}");
                    break;

                case 3:
                    Console.WriteLine("------------ Celsius to Kelvin ------------");
                    value = InputValidator.Calculate(
                        "Enter a Celsius value you want to convert into Kelvin: ");

                    result = value + 273.15;
                    Console.WriteLine($"Kelvin: {result:F2}");
                    break;

                case 4:
                    Console.WriteLine("------------ Kelvin to Celsius ------------");
                    value = InputValidator.Calculate(
                        "Enter a Kelvin value: ", false);

                    result = value - 273.15;
                    Console.WriteLine($"Celsius: {result:F2}");
                    break;
            }
        }
    }
}
