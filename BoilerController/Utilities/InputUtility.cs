using System;
using BoilerController.Enums;

namespace BoilerController.Utilities
{
    /// <summary>
    /// Perform console related functionalities
    /// </summary>
    internal class InputUtility
    {
        private static Validator validator = new ();

        /// <summary>
        /// Gets a valid menu option from the user
        /// </summary>
        /// <returns>Valid menu choice</returns>
        public static Menu GetMenuChoiceFromUser()
        {
            while (true)
            {
                string input = Console.ReadLine();
                var (isParsed, choice) = validator.ValidateMenuOption(input);
                if (isParsed)
                {
                    return choice;
                }

                Console.WriteLine("Invalid menu option. Enter number between [0-5]");
            }
        }
    }
}
