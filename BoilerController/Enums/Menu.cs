namespace BoilerController.Enums
{
    /// <summary>
    /// Defines the menu option for the boiler
    /// </summary>
    public enum Menu
    {
        /// <summary>
        /// Terminates the application
        /// </summary>
        Exit,

        /// <summary>
        /// Closes the boiler switch
        /// </summary>
        ToggleSwitch,

        /// <summary>
        /// Resets the status of the boiler to ready
        /// </summary>
        ResetStatus,

        /// <summary>
        /// Starts the boiler sequence.
        /// </summary>
        StartBoiler,

        /// <summary>
        /// Stops the boiler sequence.
        /// </summary>
        StopBoiler,

        /// <summary>
        /// Displays the event logs.
        /// </summary>
        ViewEventLog,
    }
}
