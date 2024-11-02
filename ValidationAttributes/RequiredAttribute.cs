using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class RequiredAttribute : Attribute
    {
        public RequiredAttribute()
        {
            this.ErrorMessage = null;
        }

        public string? ErrorMessage { get; private set; }


        public bool IsValid(object value)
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
