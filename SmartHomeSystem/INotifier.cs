using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Defines the contract for all notification components in the Decorator Pattern.
    /// Both the concrete component (<see cref="BasicNotifier"/>) and all decorators
    /// (<see cref="NotifierDecorator"/> subclasses) implement this interface.
    /// </summary>
    public interface INotifier
    {
        /// <summary>
        /// Sends a notification with the specified message.
        /// </summary>
        /// <param name="message">The notification text to deliver.</param>
        void Send(string message);
    }
}
