using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Day4Task1
{

    public class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message)
            : base(message)
        {
        }
    }

}
