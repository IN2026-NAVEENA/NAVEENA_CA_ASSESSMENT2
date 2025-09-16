using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BoilerController.Interface
{
    /// <summary>
    /// Provides an interface for reading and writing log data
    /// </summary>
    internal interface ILogger
    {
        /// <summary>
        /// Writes data to the file path
        /// </summary>
        /// <param name="filePath">File path to write</param>
        public void Write(string filePath);

        /// <summary>
        /// Reads data from the file path
        /// </summary>
        /// <param name="filePath">File path to read</param>
        /// <returns>Content read from the file.</returns>
        public string Read(string filePath);
    }
}
