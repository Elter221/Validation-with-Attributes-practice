using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    /// <summary>
    /// Custom attribute class that checks whether incoming string has valid length.
    /// </summary>
    public sealed class StringLengthAttribute : ValidationAttribute
    {
        public StringLengthAttribute(int minLen, int maxLen)
        {
            this.MinLen = minLen;
            this.MaxLen = maxLen;
            this.ErrorMessage = string.Format(
                    CultureInfo.InvariantCulture,
                    "length is out of range, the Maximum length allowed = {0}, the Minimum length = {1}",
                    this.MaxLen,
                    this.MinLen);
        }

        public int MinLen { get; private set; }

        public int MaxLen { get; private set; }

        public override bool IsValid(object value)
        {
            this.EnsureCorrectLength();

            int objLen = value == null ? 0 : ((string)value).Length;

            bool lenCondition = objLen >= this.MinLen && objLen <= this.MaxLen;
            return lenCondition;
        }

        private void EnsureCorrectLength()
        {
            if (this.MaxLen < 0)
            {
                this.ErrorMessage = "MaxLength is below 0";
                throw new ArgumentOutOfRangeException(this.ErrorMessage);
            }

            if (this.MaxLen < this.MinLen)
            {
                this.ErrorMessage = "MaxLength is smaller then MinLength";
                throw new ArgumentOutOfRangeException(this.ErrorMessage);
            }
        }
    }
}
