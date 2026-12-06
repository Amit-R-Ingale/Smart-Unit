
using System;

namespace smart_unit
{
    public class InputValidator
    {
        public static int GetMenuChoice(string message)
        {
            int userOption;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out userOption)
                    && userOption >= 1 && userOption <= 4)
                {
                    return userOption;
                }

                Console.WriteLine("Invalid Choice! Please enter a number between 1 and 4.");
            }
        }

        public static double Calculate(string message, bool allowNegative = true)
        {
            double value;

            while (true)
            {
                Console.Write(message);

                if (double.TryParse(Console.ReadLine(), out value)
                    && double.IsFinite(value)
                    && (allowNegative || value >= 0))
                {
                    return value;
                }

                if (!allowNegative)
                {
                    Console.WriteLine("Invalid Input! Please enter a valid non-negative number.");
                }
                else
                {
                    Console.WriteLine("Invalid Input! Please enter a valid numeric value.");
                }
            }
        }
    }
}
