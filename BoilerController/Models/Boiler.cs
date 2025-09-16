using System;
using System.Globalization;

namespace BoilerController.Models
{
    /// <summary>
    /// Represents the data model for boiler
    /// </summary>
    internal class Boiler
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Boiler"/> class.
        /// </summary>
        /// <param name="switchState">The initial state of the switch</param>
        /// <param name="status">Initial status of the boiler</param>
        /// <param name="description">Initial log message</param>
        public Boiler(bool switchState, string status)
        {
            this.Switch = switchState;
            this.Status = status;
        }

        /// <summary>
        /// Gets or sets the state of the interlock switch
        /// </summary>
        /// <value>Gets or sets the switch value</value>
        public bool Switch { get; set; }

        /// <summary>
        /// Gets or sets the status of the boiler
        /// </summary>
        /// <value>Gets or sets the status</value>
        public string Status { get; set; }
    }
}
