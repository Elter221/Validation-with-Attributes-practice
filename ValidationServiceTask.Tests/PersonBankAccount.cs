using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ValidationAttributes;

namespace ValidationServiceTask.Tests
{
    public class PersonBankAccount
    {
        [Required]
        private string country;

        public PersonBankAccount(string name, string ensuranceNum, string iban, double balance, string country)
        {
            this.Name = name;
            this.Age = 0;
            this.EnsuranceNumber = ensuranceNum != null ? ensuranceNum : string.Empty;
            this.IBAN = iban;
            this.AccountBalance = balance;
            this.country = country;
        }

        [Required, StringLength(0, 25)]
        public string Name { get; set; }

        [Range(0, 100)]
        public int? Age { get; set; }

        [Required, StringLength(7, 15)]
        public string EnsuranceNumber { get; set; }

        [Required, StringLength(22, 22)]
        public string IBAN { get; set; }

        [Range(100.0, 2000.0)]
        public double AccountBalance { get; set; }
    }
}
