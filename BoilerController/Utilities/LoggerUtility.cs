using System.IO;
using System.Text;
using BoilerController.Interface;
using BoilerController.Models;

namespace BoilerController.Utilities
{
    /// <summary>
    /// Provides an interface for reading and writing log data
    /// </summary>
    internal class LoggerUtility : ILogger
    {
        /// <summary>
        /// Writes data to the file path
        /// </summary>
        /// <param name="content">File path to write</param>
        public void Write(string content)
        {
            File.AppendAllText("BoilerLog.txt", content);
        }

        /// <summary>
        /// Reads data from the file path
        /// </summary>
        /// <param name="filePath">File path to read</param>
        /// <returns>Content read from the file.</returns>
        public string Read(string filePath)
        {
            string content = File.ReadAllText(filePath);
            return content;
        }

        /// <summary>
        /// Creates file if not exist.
        /// </summary>
        /// <returns>File path</returns>
        public string CreateFile()
        {
            string filePath = "BoilerLog.txt";
            if (File.Exists(filePath))
            {
                return filePath;
            }

            File.Create(filePath);
            return filePath;
        }
    }
}
