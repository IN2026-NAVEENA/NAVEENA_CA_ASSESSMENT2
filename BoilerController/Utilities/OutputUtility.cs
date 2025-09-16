using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoilerController.Utilities
{
    /// <summary>
    /// Perform console related functionalities
    /// </summary>
    internal class OutputUtility
    {
        /// <summary>
        /// Displays the menu for user interaction.
        /// </summary>
        public static void DisplayMenu()
        {
            Console.WriteLine("Choose an option\n" +
                "[1] Toggle Run interlock switch\n" +
                "[2] Reset Lockout\n" +
                "[3] Start the boiler sequence\n" +
                "[4] Stop the boiler sequence\n" +
                "[5] View Event log\n" +
                "[0] Exit application\n");
            Console.Write("Enter your choice: ");
        }
    }
}
