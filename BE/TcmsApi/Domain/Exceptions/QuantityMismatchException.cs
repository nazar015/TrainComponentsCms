using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Exceptions
{
    public class QuantityMismatchException : Exception
    {
        public int Id { get; set; }

        public QuantityMismatchException() { }

        public QuantityMismatchException(string message)
            : base(message) { }

        public QuantityMismatchException(string message, Exception inner)
            : base(message, inner) { }

        public QuantityMismatchException(int id)
            : base($"Cannot assign quantity to component with id {id}.")
        {
            Id = id;
        }
    }
}
