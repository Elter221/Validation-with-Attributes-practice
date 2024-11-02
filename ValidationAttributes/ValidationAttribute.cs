using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public abstract class ValidationAttribute : Attribute
    {
        public string? ErrorMessage { get; set; }

        public abstract bool IsValid(object value);
    }
}
