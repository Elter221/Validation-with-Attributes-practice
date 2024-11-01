using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    internal sealed class StringLengthAttribute : Attribute
    {
        public StringLengthAttribute(int minLen, int maxLen)
        {
            this.MinLength = minLen;
            this.MaxLength = maxLen;
            this.ErrorMessage = null;
        }

        public int MinLength { get; private set; }

        public int MaxLength { get; private set; }

        public string? ErrorMessage { get; private set; }

        public bool IsValid(object value)
        {
            this.EnsureCorrectLength();

            int objLen = value == null ? 0 : ((string)value).Length;
            bool lenCondition = objLen >= this.MinLength && objLen <= this.MaxLength;
            this.ErrorMessage = lenCondition ? null :
                string.Format(
                    CultureInfo.InvariantCulture,
                    "length is out of range, the Maximum length allowed = {0}, the Minimum length = {1}",
                    this.MaxLength,
                    this.MinLength);
            return lenCondition;
        }

        private void EnsureCorrectLength()
        {
            if (this.MaxLength < 0)
            {
                this.ErrorMessage = "MaxLength is below 0";
                throw new ArgumentOutOfRangeException(this.ErrorMessage);
            }

            if (this.MaxLength < this.MinLength)
            {
                this.ErrorMessage = "MaxLength is smaller then MinLength";
                throw new ArgumentOutOfRangeException(this.ErrorMessage);
            }
        }
    }
}
