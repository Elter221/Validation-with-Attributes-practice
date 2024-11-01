using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    internal sealed class RequiredAttribute : Attribute
    {
        public RequiredAttribute(bool canBeEmpty)
        {
            this.CanBeEmpty = canBeEmpty;
            this.ErrorMessage = null;
        }

        public string? ErrorMessage { get; private set; }

        public bool CanBeEmpty { get; private set; }

        public bool IsRequired(object value)
        {
            if (value == null)
            {
                return false;
            }

            var stringValue = value as string;
            if (stringValue != null && !this.CanBeEmpty)
            {
                this.ErrorMessage = "Empty values are not allowed for";
                return stringValue.Trim().Length != 0;
            }

            return true;
        }
    }
}
