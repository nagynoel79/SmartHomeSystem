using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Defines the contract for a forward-only, read-only cursor over a sequence of strings.
    /// Part of the Iterator Pattern implementation.
    /// </summary>
    public interface IIterator
    {
        /// <summary>
        /// Returns <c>true</c> if the iteration has more elements.
        /// </summary>
        bool HasNext();

        /// <summary>
        /// Returns the next element in the iteration and advances the cursor.
        /// </summary>
        /// <returns>The next string element.</returns>
        string Next();
    }
}
