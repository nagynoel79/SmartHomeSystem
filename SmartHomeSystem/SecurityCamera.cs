using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// The real subject in the Proxy Pattern.
    /// Represents an actual security camera that displays its live feed.
    /// Access to this class is controlled by <see cref="CameraProxy"/>.
    /// </summary>
    public class SecurityCamera : ICameraStream
    {
        /// <summary>
        /// Displays the current camera feed to the console.
        /// </summary>
        /// <returns><c>true</c> after the feed has been displayed successfully.</returns>
        public bool DisplayStream()
        {
            Console.WriteLine("Camera preview: No motion detected around the property.");
            return true;
        }
    }
}
