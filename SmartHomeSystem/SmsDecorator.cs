using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Concrete decorator in the Decorator Pattern.
    /// Extends any <see cref="INotifier"/> with an additional SMS notification
    /// by first calling the wrapped notifier and then sending an SMS message.
    /// </summary>
    public class SmsDecorator : NotifierDecorator
    {
        /// <summary>
        /// Initialises the SMS decorator with the notifier to wrap.
        /// </summary>
        /// <param name="notifier">The underlying <see cref="INotifier"/> to decorate.</param>
        public SmsDecorator(INotifier notifier) : base(notifier)
        {
        }

        /// <summary>
        /// Sends the notification via the wrapped notifier, then additionally via SMS.
        /// </summary>
        /// <param name="message">The notification text to send.</param>
        public override void Send(string message)
        {
            base.Send(message);
            SendSms(message);
        }

        /// <summary>
        /// Simulates dispatching an SMS message to the console.
        /// </summary>
        /// <param name="message">The text to send via SMS.</param>
        private void SendSms(string message)
        {
            Console.WriteLine($"[SMS Notifier] Message sent via SMS: {message}");
        }
    }
}
