using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Abstract base decorator in the Decorator Pattern.
    /// Wraps an existing <see cref="INotifier"/> and delegates the
    /// <see cref="Send"/> call to it, enabling concrete decorators to
    /// extend the behaviour before or after delegation.
    /// </summary>
    public abstract class NotifierDecorator : INotifier
    {
        /// <summary>The wrapped notifier whose behaviour is being extended.</summary>
        protected INotifier _wrappedNotifier;

        /// <summary>
        /// Initialises the decorator with the notifier to wrap.
        /// </summary>
        /// <param name="notifier">The <see cref="INotifier"/> to decorate.</param>
        public NotifierDecorator(INotifier notifier)
        {
            _wrappedNotifier = notifier;
        }

        /// <summary>
        /// Forwards the message to the wrapped notifier.
        /// Override in subclasses to add extra notification behaviour.
        /// </summary>
        /// <param name="message">The notification text to send.</param>
        public virtual void Send(string message)
        {
            _wrappedNotifier.Send(message);
        }
    }
}