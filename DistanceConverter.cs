
using System;

namespace smart_unit
{
    public class DistanceConverter
    {
        public static void Distance()
        {
            int userOption;
            double value;
            double result;

            Console.WriteLine("============ Distance Conversion ============");
            Console.WriteLine("1. Kilometers to Miles");
            Console.WriteLine("2. Miles to Kilometers");
            Console.WriteLine("3. Meters to Feet");
            Console.WriteLine("4. Feet to Meters");
            Console.WriteLine();

            userOption = InputValidator.GetMenuChoice(
                "Select your option for converting the value: ");

            switch (userOption)
            {
                case 1:
                    Console.WriteLine("------------ Kilometers to Miles ------------");
                    value = InputValidator.Calculate(
                        "Enter a Kilometers value you want to convert into Miles: ", false);

                    result = value * 0.621371;
                    Console.WriteLine($"Miles: {result:F2}");
                    break;

                case 2:
                    Console.WriteLine("------------ Miles to Kilometers ------------");
                    value = InputValidator.Calculate(
                        "Enter a Miles value you want to convert into Kilometers: ", false);

                    result = value * 1.60934;
                    Console.WriteLine($"Kilometers: {result:F2}");
                    break;

                case 3:
                    Console.WriteLine("------------ Meters to Feet ------------");
                    value = InputValidator.Calculate(
                        "Enter a Meters value you want to convert into Feet: ", false);

                    result = value * 3.28084;
                    Console.WriteLine($"Feet: {result:F2}");
                    break;

                case 4:
                    Console.WriteLine("------------ Feet to Meters ------------");
                    value = InputValidator.Calculate(
                        "Enter a Feet value you want to convert into Meters: ", false);

                    result = value * 0.3048;
                    Console.WriteLine($"Meters: {result:F2}");
                    break;
            }
        }
    }
}
