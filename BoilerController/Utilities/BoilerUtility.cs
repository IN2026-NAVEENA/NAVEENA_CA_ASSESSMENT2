using System;
using System.Threading.Tasks;
using System.Timers;
using BoilerController.Constants;
using BoilerController.Enums;
using BoilerController.Models;

namespace BoilerController.Utilities
{
    /// <summary>
    /// Provides utility methods for boiler controller
    /// </summary>
    internal class BoilerUtility
    {
        private static LoggerUtility log = new LoggerUtility();

        /// <summary>
        /// Gets or sets the boiler controller
        /// </summary>
        /// <value>Gets or sets the boiler</value>
        public Boiler Boiler { get; set; } = new Boiler(true, BoilerStatus.Lockout.ToString());

        /// <summary>
        /// Toggles the boiler switch to closed state
        /// </summary>
        public void ToggleSwitch()
        {
            this.Boiler.Switch = false;
            Console.WriteLine("The boiler switch is closed!");
            log.Write($"{DateTime.Now}:The boiler switch is closed!\n");
        }

        /// <summary>
        /// Resets the boiler status to ready.
        /// </summary>
        public void ResetBoilerStatus()
        {
            if (this.Boiler.Switch == false)
            {
                this.Boiler.Status = BoilerStatus.Ready.ToString();
                Console.WriteLine("Boiler status changed to ready!");
                log.Write($"{DateTime.Now}:Boiler status changed to ready!\n");
                return;
            }

            Console.WriteLine("The boiler switch is opened. Toggle the switch to reset the boiler.");
            log.Write($"{DateTime.Now}:The boiler switch is opened. Toggle the switch to reset the boiler.\n");
        }

        /// <summary>
        /// Starts the sequence of the boiler.
        /// </summary>
        /// <param name="time">Sets the time interval of boiler phase</param>
        public void StartBoiler(int time)
        {
            if (this.Boiler.Switch != false)
            {
                Console.WriteLine("The boiler switch is opened. Toggle the switch to reset the boiler.");
            }

            Timer timer = new Timer(time);
            timer.Elapsed += this.RunBoilerSequence;
            timer.AutoReset = false;
            timer.Start();
        }

        /// <summary>
        /// Stopes the boiler controller.
        /// </summary>
        public void StopBoiler()
        {
            if (this.Boiler.Status == BoilerStatus.Operation.ToString())
            {
                this.Boiler.Switch = false;
                this.Boiler.Status = BoilerStatus.Lockout.ToString();
                Console.WriteLine("Boiler controller has stopped");
                log.Write($"{DateTime.Now}:Boiler controller has stopped\n");
                return;
            }

            Console.WriteLine("Boiler is not in operational status to stop!");
            log.Write($"{DateTime.Now}:Boiler is not in operational status to stop!\n");
        }

        /// <summary>
        /// Starts running the sequence of the boiler controller
        /// </summary>
        /// <param name="obj">The sender's object</param>
        /// <param name="e">Elapsed event args</param>
        public void RunBoilerSequence(object obj, ElapsedEventArgs e)
        {
            switch (this.Boiler.Status)
            {
                case "Lockout":
                    Console.WriteLine("Reset the boiler to ready status");
                    return;
                case "Ready":
                    Console.WriteLine("Pre purge phase started");
                    log.Write($"{DateTime.Now}:Pre purge phase started\n");
                    this.Boiler.Status = BoilerStatus.PrePurge.ToString();
                    this.StartBoiler(TimeConstant.TimeInterval);
                    break;
                case "PrePurge":
                    Console.WriteLine("Ignition phase started");
                    log.Write($"{DateTime.Now}:Ignition phase started\n");
                    this.Boiler.Status = BoilerStatus.Ignition.ToString();
                    this.StartBoiler(TimeConstant.TimeInterval);
                    break;
                case "Ignition":
                    Console.WriteLine("Operational phase started");
                    log.Write($"{DateTime.Now}:Operational phase started\n");
                    this.Boiler.Status = BoilerStatus.Operation.ToString();
                    return;
            }
        }
    }
}
