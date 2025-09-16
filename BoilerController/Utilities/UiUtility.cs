using System;
using BoilerController.Constants;
using BoilerController.Enums;
using BoilerController.Models;

namespace BoilerController.Utilities
{
    /// <summary>
    /// Provides utility methods to manage the console operations
    /// </summary>
    internal class UiUtility
    {
        /// <summary>
        /// Runs the boiler menu for user interaction
        /// </summary>
        public static void RunBoilerMenu()
        {
            var boilerUtility = new BoilerUtility();
            var loggerUtility = new LoggerUtility();
            loggerUtility.Write("Boiler controller initialized");
            string filePath = loggerUtility.CreateFile();
            bool isExitRequired = false;
            do
            {
                OutputUtility.DisplayMenu();
                var choice = InputUtility.GetMenuChoiceFromUser();
                switch (choice)
                {
                    case Menu.ToggleSwitch:
                        boilerUtility.ToggleSwitch();
                        break;
                    case Menu.ResetStatus:
                        boilerUtility.ResetBoilerStatus();
                        break;
                    case Menu.StartBoiler:
                        boilerUtility.StartBoiler(TimeConstant.StartTime);
                        break;
                    case Menu.StopBoiler:
                        boilerUtility.StopBoiler();
                        break;
                    case Menu.ViewEventLog:
                        string content = loggerUtility.Read(filePath);
                        Console.WriteLine(content);
                        break;
                    case Menu.Exit:
                        isExitRequired = true;
                        break;
                }
            }
            while (!isExitRequired);
        }
    }
}
