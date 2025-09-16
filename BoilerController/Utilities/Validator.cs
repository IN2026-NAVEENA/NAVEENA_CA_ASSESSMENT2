using System;
using BoilerController.Enums;
using static BoilerController.Enums.Menu;

namespace BoilerController.Utilities
{
    /// <summary>
    /// Provides utility methods for validating user input.
    /// </summary>
    internal class Validator
    {
        /// <summary>
        /// Validates if the user input is a valid menu option
        /// </summary>
        /// <param name="userChoice">User input</param>
        /// <returns>Whether try parse was successful and the value of the try parse.</returns>
        public (bool, Menu) ValidateMenuOption(string userChoice)
        {
            var value = int.TryParse(userChoice, out int number) && Enum.IsDefined(typeof(Menu), number);
            return (value, (Menu)number);
        }
    }
}
