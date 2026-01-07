using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wherer_house_managment_system.Exceptions
{
    public class InsufficientQuantityException : Exception
    {
        public InsufficientQuantityException(string product)
            : base($"Insufficient stock for: {product}") { }
    }
}
