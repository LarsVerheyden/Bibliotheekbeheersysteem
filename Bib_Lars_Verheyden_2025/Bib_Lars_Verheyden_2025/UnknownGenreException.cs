using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bib_Lars_Verheyden_2025
{
    internal class UnknownGenreException :Exception
    {
        public UnknownGenreException(string message) : base(message)
        {

        }
    }
}
