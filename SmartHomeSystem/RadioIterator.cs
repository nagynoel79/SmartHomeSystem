using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Concrete iterator in the Iterator Pattern.
    /// Sequentially traverses the radio channels held by a <see cref="SmartRadio"/>
    /// without exposing its internal collection to the caller.
    /// </summary>
    public class RadioIterator : IIterator
    {
        private SmartRadio _radio;
        private int _currentPosition = 0;

        /// <summary>
        /// Initialises the iterator with the radio whose channels will be traversed.
        /// </summary>
        /// <param name="radio">The <see cref="SmartRadio"/> to iterate over.</param>
        public RadioIterator(SmartRadio radio)
        {
            _radio = radio;
        }

        /// <summary>
        /// Determines whether there are more channels to iterate over.
        /// </summary>
        /// <returns><c>true</c> if a subsequent call to <see cref="Next"/> will succeed.</returns>
        public bool HasNext()
        {
            return _currentPosition < _radio.Count;
        }

        /// <summary>
        /// Advances the iterator and returns the next channel name.
        /// </summary>
        /// <returns>The channel name at the current position.</returns>
        public string Next()
        {
            string channel = _radio.GetChannelAt(_currentPosition);
            _currentPosition++;
            return channel;
        }
    }
}
