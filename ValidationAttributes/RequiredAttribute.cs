using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    /// <summary>
    /// Custom attribute class that checks if the value of the field/property is required.
    /// </summary>
    public sealed class RequiredAttribute : ValidationAttribute
    {
        public RequiredAttribute()
        {
            this.ErrorMessage = "parameter must be set";
        }

        public override bool IsValid(object value)
        {
            if (value == null)
            {
                return false;
            }

            return true;
        }
    }
}
