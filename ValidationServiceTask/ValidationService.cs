using System.Reflection;

namespace ValidationServiceTask
{
    public class ValidationService
    {
        public ValidationService()
        {
        }

        private string? ResultMessage { get; set; }

        public static string Validate<T>(T obj)
        {
            foreach (PropertyInfo item in typeof(T).GetProperties())
            {
                foreach (Attribute att in Attribute.GetCustomAttributes(item, typeof(RequiredAttribute)))
                {
                    
                }
            }
        }
    }
}
