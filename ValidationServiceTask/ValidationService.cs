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
            this.ResultMessage = new List<string>();
            this.count = 1;
        }

        private List<string> ResultMessage { get; set; }

        /// <summary>
        /// Method to validate objects fields and properties using attributes.
        /// </summary>
        /// <typeparam name="T"> Generic type T. </typeparam>
        /// <param name="obj"> Object to inspect. </param>
        /// <param name="logs"> Out logs list, to check the errors, if they exist. </param>
        /// <returns> True, if everything is valid, otherwise false. </returns>
        public bool Validate<T>(T obj, out List<string> logs)
        {
            this.count = 1;

            var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
#pragma warning disable S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields
            var fields = typeof(T).GetFields(BindingFlags.NonPublic | BindingFlags.Instance)
                .Where(field => !field.Name.Contains("k__BackingField"));
#pragma warning restore S3011 // Reflection should not be used to increase accessibility of classes, methods, or fields

            foreach (FieldInfo item in fields)
            {
                foreach (var att in item.GetCustomAttributes<ValidationAttribute>())
                {
                    if (!att.IsValid(item.GetValue(obj!) !))
                    {
                        this.AddMessage($@"{{{item.Name}}} " + att.ErrorMessage!);
                    }
                }
            }

            foreach (PropertyInfo item in props)
            {
                foreach (var att in item.GetCustomAttributes<ValidationAttribute>())
                {
                    if (!att.IsValid(item.GetValue(obj!) !))
                    {
                        this.AddMessage($@"{{{item.Name}}} " + att.ErrorMessage!);
                    }
                }
            }

            logs = new List<string>(this.ResultMessage);

            this.ResultMessage.Clear();

            return logs.Count == 0;
        }

        /// <summary>
        /// Method to add error messages
        /// </summary>
        /// <param name="partMessage"> Error message to save. </param>
        /// <exception cref="ArgumentNullException">If null, throw exception. </exception>
        private void AddMessage(string partMessage)
        {
            if (partMessage == null)
            {
                throw new ArgumentNullException(nameof(partMessage));
            }

            this.ResultMessage.Add($"{this.count}. " + partMessage);
            this.count++;
        }
    }
}
