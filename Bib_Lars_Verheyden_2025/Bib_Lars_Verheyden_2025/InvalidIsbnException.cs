using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bib_Lars_Verheyden_2025
{
    internal class InvalidIsbnException : Exception
    {
        public InvalidIsbnException(string message) : base(message)
        {

        }
    }
}
