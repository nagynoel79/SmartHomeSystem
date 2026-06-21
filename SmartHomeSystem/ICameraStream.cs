using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Common interface for the Proxy Pattern's subject hierarchy.
    /// Both <see cref="SecurityCamera"/> (real subject) and
    /// <see cref="CameraProxy"/> (proxy) implement this contract.
    /// </summary>
    public interface ICameraStream
    {
        /// <summary>
        /// Displays the camera stream (or initiates the authentication flow in the proxy).
        /// </summary>
        /// <returns><c>true</c> if the stream was displayed successfully; otherwise <c>false</c>.</returns>
        bool DisplayStream();
    }
}
