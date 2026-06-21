using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Application entry point. Demonstrates three design patterns in a simulated Smart Home context:
    /// Iterator (SmartRadio), Proxy (CameraProxy), and Decorator (SmsDecorator).
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Smart Home System Starting ---\n");

            // ── Iterator Pattern ──────────────────────────────────────────────
            Console.WriteLine("Listing available radio channels");
            IIterable radio = new SmartRadio();
            IIterator iterator = radio.CreateIterator();

            while (iterator.HasNext())
            {
                string channel = iterator.Next();
                Console.WriteLine("Available channel: " + channel);
            }

            Console.WriteLine("\n------------------------------------\n");

            // ── Proxy Pattern ─────────────────────────────────────────────────
            Console.WriteLine("Opening security camera");
            ICameraStream cameraAccess = new CameraProxy();

            if (cameraAccess.DisplayStream())
            {
                Console.WriteLine("\n------------------------------------\n");

                // ── Decorator Pattern ─────────────────────────────────────────
                Console.WriteLine("Sending smart alert\n");

                INotifier basicNotifier = new BasicNotifier();
                INotifier smartNotifier = new SmsDecorator(basicNotifier);

                smartNotifier.Send("Alert: Motion detected around the property!");
            }

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }
    }
}
