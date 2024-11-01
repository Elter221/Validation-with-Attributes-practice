using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    internal sealed class RangeAttribute : Attribute
    {
        public RangeAttribute(int min, int max)
        {
            this.Min = min;
            this.Max = max;
            this.ErrorMessage = null;
        }

        public int Min { get; private set; }

        public int Max { get; private set; }

        public string? ErrorMessage { get; private set; }

        public bool InRange(object value)
        {
            this.EnsureCorrectBorders();

            int objIntVal = (int)value;
            bool conditionMet = objIntVal >= this.Min && objIntVal <= this.Max;
            this.ErrorMessage = conditionMet ?
                this.ErrorMessage :
                string.Format(CultureInfo.InvariantCulture, "Object is out of Range({0},{1})", this.Min, this.Max);
            return conditionMet;
        }

        private void EnsureCorrectBorders()
        {
            if (this.Max < 0)
            {
                this.ErrorMessage = "Max border is below 0";
                throw new ArgumentOutOfRangeException(this.ErrorMessage);
            }

            if (this.Max < this.Min)
            {
                this.ErrorMessage = "Max border is smaller then Min one";
                throw new ArgumentOutOfRangeException(this.ErrorMessage);
            }
        }
    }
}
