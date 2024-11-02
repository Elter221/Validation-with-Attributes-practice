using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ValidationAttributes
{
    public sealed class RangeAttribute : ValidationAttribute
    {
        public RangeAttribute(int min, int max)
        {
            this.Min = min;
            this.Max = max;
            this.ErrorMessage = null;
        }

        public RangeAttribute(double min, double max)
        {
            this.MinDouble = min;
            this.MaxDouble = max;
            this.ErrorMessage = null;
        }

        public double MinDouble { get; private set; } = double.NaN;

        public double MaxDouble { get; private set; } = double.NaN;

        public int Min { get; private set; } = int.MinValue;

        public int Max { get; private set; } = int.MaxValue;

        public new string? ErrorMessage { get; private set; }

        public override bool IsValid(object value)
        {
            this.EnsureCorrectBorders();

            bool conditionMet = false;
            if (!double.IsNaN(this.MinDouble))
            {
                double doubleVal = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                conditionMet = doubleVal >= this.MinDouble && doubleVal <= this.MaxDouble;
                this.ErrorMessage = conditionMet ?
                    this.ErrorMessage :
                    string.Format(CultureInfo.InvariantCulture, "Double object is out of Range({0},{1})", this.MinDouble, this.MaxDouble);
            }
            else if (this.Min != int.MinValue)
            {
                int intVal = Convert.ToInt32(value, CultureInfo.InvariantCulture);
                conditionMet = intVal >= this.Min && intVal <= this.Max;
                this.ErrorMessage = conditionMet ?
                    this.ErrorMessage :
                    string.Format(CultureInfo.InvariantCulture, "Object is out of Range({0},{1})", this.Min, this.Max);
            }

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
