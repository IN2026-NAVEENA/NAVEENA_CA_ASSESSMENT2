using System;
using BoilerController.Utilities;

namespace Assignments
{
    /// <summary>
    /// Entry point for the boiler controller system
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Start of the application
        /// </summary>
        public static void Main()
        {
            Console.WriteLine("Boiler Controller Initialized\n");
            UiUtility.RunBoilerMenu();
        }
    }
}