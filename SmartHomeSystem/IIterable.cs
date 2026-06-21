using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartHomeSystem
{
    /// <summary>
    /// Marks a collection as iterable via the Iterator Pattern.
    /// Implementors must provide a factory method that returns an
    /// <see cref="IIterator"/> for the collection's elements.
    /// </summary>
    public interface IIterable
    {
        /// <summary>
        /// Creates a new iterator positioned before the first element.
        /// </summary>
        /// <returns>An <see cref="IIterator"/> for this collection.</returns>
        IIterator CreateIterator();
    }
}
