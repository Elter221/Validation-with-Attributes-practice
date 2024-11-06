using System.Reflection;
using NUnit.Framework;
using ValidationAttributes;
using RangeAttribute = ValidationAttributes.RangeAttribute;

namespace ValidationServiceTask.Tests
{
    [TestFixture]
    public class ValidationServiceTests
    {
        private readonly string name = "Vladislav Dudik";

        private readonly string ensuranceNum = "02752963";

        private readonly string iban = "DE89370400440532013000";

        private readonly string country = "Germany";

        private readonly double balance = 1000.0;

        private readonly int age = 23;

        private List<string>? logs;

        [Test]
        public void CorrertValuesValidateTest()
        {
            PersonBankAccount acc = new PersonBankAccount(this.name, this.ensuranceNum, this.iban, this.balance, this.country) { Age = this.age };
            ValidationService service = new ValidationService();

            Assert.IsTrue(service.Validate(acc, out this.logs));
        }

        [Test]
        public void IncorretNameValidateTest()
        {
            PersonBankAccount longName = new PersonBankAccount("Reaaaaaaly longgggggg naaaaaaaaaaaame", this.ensuranceNum, this.iban, this.balance, this.country);
            ValidationService service = new ValidationService();

            Assert.IsFalse(service.Validate(longName, out this.logs));

            var prop = longName.GetType().GetProperty("Name");
            var attLength = prop !.GetCustomAttribute<StringLengthAttribute>() !;
            Assert.AreEqual(
                this.logs[0],
                $@"1. {{{prop !.Name}}} {attLength.ErrorMessage}");

            PersonBankAccount emptyName = new PersonBankAccount(null!, this.ensuranceNum, this.iban, this.balance, this.country);

            Assert.IsFalse(service.Validate(emptyName, out this.logs));

            var attRequired = prop.GetCustomAttribute<RequiredAttribute>() !;
            Assert.AreEqual(
                this.logs[0],
                $@"1. {{{prop!.Name}}} {attRequired.ErrorMessage}");

            Assert.IsFalse(service.Validate(emptyName, out _));
        }

        [Test]
        public void IncorretAgeValidateTest()
        {
            PersonBankAccount ageOutOfRange = new PersonBankAccount(this.name, this.ensuranceNum, this.iban, this.balance, this.country) { Age = 200 };
            ValidationService service = new ValidationService();

            Assert.IsFalse(service.Validate(ageOutOfRange, out this.logs));

            var prop = ageOutOfRange.GetType().GetProperty("Age") !;
            var attRequired = prop.GetCustomAttribute<RangeAttribute>() !;

            Assert.AreEqual(
                this.logs[0],
                $@"1. {{{prop!.Name}}} {attRequired.ErrorMessage}");
        }

        [Test]
        public void BalanceOutOfRangeValidateTest()
        {
            PersonBankAccount balanceOutOfRange = new PersonBankAccount(this.name, this.ensuranceNum, this.iban, 100000.0, this.country);
            ValidationService service = new ValidationService();

            Assert.IsFalse(service.Validate(balanceOutOfRange, out this.logs));

            var prop = balanceOutOfRange.GetType().GetProperty("AccountBalance") !;
            var attDoubleRange = prop.GetCustomAttribute<RangeAttribute>() !;

            Assert.AreEqual(
                this.logs[0],
                $@"1. {{{prop!.Name}}} {attDoubleRange.ErrorMessage}");
        }

        [Test]
        public void EmptyFieldCountryTest()
        {
            PersonBankAccount emptyFieldCountry = new PersonBankAccount(this.name, this.ensuranceNum, this.iban, this.balance, null!);
            ValidationService service = new ValidationService();

            Assert.IsFalse(service.Validate(emptyFieldCountry, out this.logs));

            var field = emptyFieldCountry.GetType().GetField("country", BindingFlags.NonPublic | BindingFlags.Instance) !;
            var attRequired = field.GetCustomAttribute<RequiredAttribute>() !;

            Assert.AreEqual(
                this.logs[0],
                $@"1. {{{field!.Name}}} {attRequired.ErrorMessage}");
        }
    }
}
