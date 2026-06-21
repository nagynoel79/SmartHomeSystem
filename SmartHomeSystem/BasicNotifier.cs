using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Concrete component in the Decorator Pattern.
    /// Provides the baseline notification behaviour: printing the message to the console.
    /// Additional notification channels (e.g. SMS) are added by wrapping this class
    /// in one or more <see cref="NotifierDecorator"/> subclasses.
    /// </summary>
    public class BasicNotifier : INotifier
    {
        /// <summary>
        /// Sends a basic console notification with the supplied message.
        /// </summary>
        /// <param name="message">The notification text to display.</param>
        public void Send(string message)
        {
            Console.WriteLine($"[Default Notifier] Message: {message}");
        }
    }
}
