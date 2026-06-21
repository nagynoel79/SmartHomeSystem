using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Proxy Pattern implementation for camera access control.
    /// Guards the real <see cref="SecurityCamera"/> behind PIN authentication.
    /// The camera feed is only displayed if the user provides the correct PIN.
    /// </summary>
    public class CameraProxy : ICameraStream
    {
        private SecurityCamera _realCamera;
        private readonly string _correctPin = "1234";

        /// <summary>
        /// Prompts the user for a PIN code and, if correct, delegates the stream
        /// display to the underlying <see cref="SecurityCamera"/>.
        /// </summary>
        /// <returns>
        /// <c>true</c> if authentication succeeded and the stream was displayed;
        /// <c>false</c> if the PIN was incorrect.
        /// </returns>
        public bool DisplayStream()
        {
            Console.WriteLine("\n[Security System] Authentication required to access camera!");
            Console.Write("Please enter PIN code: ");
            string input = Console.ReadLine();

            if (input == _correctPin)
            {
                if (_realCamera == null)
                {
                    _realCamera = new SecurityCamera();
                }
                Console.WriteLine("Authentication successful!");
                _realCamera.DisplayStream();
                return true;
            }
            else
            {
                Console.WriteLine("Invalid PIN! Unable to display camera feed.");
                return false;
            }
        }
    }
}
