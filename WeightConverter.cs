
using System;

namespace smart_unit
{
    public class WeightConverter
    {
        public static void Weight()
        {
            int userOption;
            double value;
            double result;

            Console.WriteLine("============ Weight Conversion ============");
            Console.WriteLine("1. Kilograms to Pounds");
            Console.WriteLine("2. Pounds to Kilograms");
            Console.WriteLine("3. Grams to Kilograms");
            Console.WriteLine("4. Kilograms to Grams");
            Console.WriteLine();

            userOption = InputValidator.GetMenuChoice(
                "Select your option for converting the value: ");

            switch (userOption)
            {
                case 1:
                    Console.WriteLine("------------ Kilograms to Pounds ------------");
                    value = InputValidator.Calculate(
                        "Enter a Kilograms value you want to convert into Pounds: ", false);

                    result = value * 2.20462;
                    Console.WriteLine($"Pounds: {result:F2}");
                    break;

                case 2:
                    Console.WriteLine("------------ Pounds to Kilograms ------------");
                    value = InputValidator.Calculate(
                        "Enter a Pounds value you want to convert into Kilograms: ", false);

                    result = value * 0.453592;
                    Console.WriteLine($"Kilograms: {result:F2}");
                    break;

                case 3:
                    Console.WriteLine("------------ Grams to Kilograms ------------");
                    value = InputValidator.Calculate(
                        "Enter a Grams value you want to convert into Kilograms: ", false);

                    result = value / 1000;
                    Console.WriteLine($"Kilograms: {result:F2}");
                    break;

                case 4:
                    Console.WriteLine("------------ Kilograms to Grams ------------");
                    value = InputValidator.Calculate(
                        "Enter a Kilograms value you want to convert into Grams: ", false);

                    result = value * 1000;
                    Console.WriteLine($"Grams: {result:F2}");
                    break;
            }
        }
    }
}
