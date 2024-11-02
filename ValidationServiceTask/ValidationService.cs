using System.ComponentModel;
using System.Reflection;
using System.Text;
using ValidationAttributes;

namespace ValidationServiceTask
{
    public class ValidationService
    {
        private int count;

        public ValidationService()
        {
            this.ResultMessage = new StringBuilder(string.Empty);
            this.count = 1;
        }

        public string? FinalMessage { get; set; }

        private StringBuilder ResultMessage { get; set; }

        public string Validate<T>(T obj)
        {
            foreach (PropertyInfo item in typeof(T).GetProperties())
            {
                foreach (var att in item.GetCustomAttributes<ValidationAttribute>())
                {
                    if (!att.IsValid(obj!))
                    {
                        this.AddMessage($@"{{{item.GetValue(obj) !}}} " + att.ErrorMessage!);
                    }
                    else
                    {
                        this.AddMessage(item.GetValue(obj) !.ToString() + " is valid");
                    }
                }
            }

            this.FinalMessage = this.ResultMessage.ToString();

            this.count = 1;

            return this.FinalMessage;
        }

        private void AddMessage(string partMessage)
        {
            if (partMessage == null)
            {
                throw new ArgumentNullException(nameof(partMessage));
            }

            this.ResultMessage.Append($"{this.count}. " + partMessage + Environment.NewLine);
            this.count++;
        }
    }
}
