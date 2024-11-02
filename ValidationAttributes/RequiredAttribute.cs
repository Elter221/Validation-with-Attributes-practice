using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    public sealed class RequiredAttribute : ValidationAttribute
    {
        public RequiredAttribute()
        {
            this.ErrorMessage = null;
        }

        public new string? ErrorMessage { get; private set; }


        public override bool IsValid(object value)
        {
            if (value == null)
            {
                this.ErrorMessage = "Required Parameter is not set";
                return false;
            }

            return true;
        }
    }
}
