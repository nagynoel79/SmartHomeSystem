using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Concrete iterable in the Iterator Pattern.
    /// Stores a list of radio channel names and provides an
    /// <see cref="IIterator"/> to traverse them without exposing
    /// the underlying <see cref="List{T}"/> collection.
    /// </summary>
    public class SmartRadio : IIterable
    {
        private List<string> _channels = new List<string>();

        /// <summary>
        /// Initialises the radio with a default set of broadcast channels.
        /// </summary>
        public SmartRadio()
        {
            _channels.Add("Retro Radio");
            _channels.Add("Petofi Radio");
            _channels.Add("Kossuth Radio");
            _channels.Add("Radio 1");
        }

        /// <summary>
        /// Returns the channel name at the specified index.
        /// </summary>
        /// <param name="index">Zero-based index into the channel list.</param>
        /// <returns>The channel name at <paramref name="index"/>.</returns>
        public string GetChannelAt(int index)
        {
            return _channels[index];
        }

        /// <summary>Gets the total number of available channels.</summary>
        public int Count { get { return _channels.Count; } }

        /// <summary>
        /// Creates and returns a new <see cref="RadioIterator"/> for this radio.
        /// </summary>
        /// <returns>An <see cref="IIterator"/> that traverses the channel list.</returns>
        public IIterator CreateIterator()
        {
            return new RadioIterator(this);
        }
    }
}
