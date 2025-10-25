using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5_part_2
{
    public class PasswordComplexityException : ApplicationException
    {
        public PasswordComplexityException() : base()
        {
        }

        public PasswordComplexityException(string message) : base(message)
        {
        }

        public PasswordComplexityException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
