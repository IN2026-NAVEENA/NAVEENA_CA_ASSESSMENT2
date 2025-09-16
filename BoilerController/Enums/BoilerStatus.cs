namespace BoilerController.Enums
{
    /// <summary>
    /// Defines the status of the boiler controller
    /// </summary>
    public enum BoilerStatus
    {
        /// <summary>
        /// The initial status of the boiler.
        /// </summary>
        Lockout,

        /// <summary>
        /// After resetting the boiler, the boiler is ready to start simulation.
        /// </summary>
        Ready,

        /// <summary>
        /// Represents the initial phase of the boiler after simulation
        /// </summary>
        PrePurge,

        /// <summary>
        /// Represents the ignition phase of the boiler.
        /// </summary>
        Ignition,

        /// <summary>
        /// Represents that the boiler is in operational phase.
        /// </summary>
        Operation,
    }
}
