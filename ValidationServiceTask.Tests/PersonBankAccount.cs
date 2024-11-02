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
        public PersonBankAccount(string name, string ensuranceNum, string iban, double balance)
        {
            this.Name = name;
            this.Age = null;
            this.EnsuranceNumber = ensuranceNum != null ? ensuranceNum : string.Empty;
            this.IBAN = iban;
            this.AccountBalance = balance;
        }

        [Required]
        public string Name { get; set; }

        [Range(0, 100)]
        public int? Age { get; set; }

        [Required, StringLength(7, 15)]
        public string EnsuranceNumber { get; set; }

        [Required, StringLength(16, 16)]
        public string IBAN { get; set; }

        [Range(100.0, 2000.0)]
        public double AccountBalance { get; set; }
    }
}
