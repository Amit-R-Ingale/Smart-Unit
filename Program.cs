
using System;

namespace smart_unit
{
    class Program
    {
        static void Main()
        {
            int userOption1;
            bool isContinue = true;

            while (isContinue)
            {
                Menu.DisplayMainMenu();

                userOption1 = InputValidator.GetMenuChoice(
                    "Select an option: ");

                switch (userOption1)
                {
                    case 1:
                        TemperatureConverter.Temperature();
                        break;

                    case 2:
                        DistanceConverter.Distance();
                        break;

                    case 3:
                        WeightConverter.Weight();
                        break;

                    case 4:
                        Console.WriteLine(
                            "Thank you for using SMART UNIT!.......");

                        isContinue = false;
                        break;
                }
            }
        }
    }
}
