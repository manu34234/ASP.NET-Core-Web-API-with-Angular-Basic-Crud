using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using webapi;
using Xunit;

namespace webapi.tests
{
    public class CustomerValidationTests
    {
        [Fact]
        public void Customer_requires_firstname_and_lastname()
        {
            var customer = new Customer
            {
                Firstname = null,
                Lastname = null
            };
            var errors = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                customer,
                new ValidationContext(customer),
                errors,
                validateAllProperties: true);

            Assert.False(isValid);
            Assert.Contains(errors, error => error.MemberNames.Contains(nameof(Customer.Firstname)));
            Assert.Contains(errors, error => error.MemberNames.Contains(nameof(Customer.Lastname)));
        }

        [Fact]
        public void Customer_with_names_passes_validation()
        {
            var customer = new Customer
            {
                Firstname = "Ada",
                Lastname = "Lovelace"
            };
            var errors = new List<ValidationResult>();

            var isValid = Validator.TryValidateObject(
                customer,
                new ValidationContext(customer),
                errors,
                validateAllProperties: true);

            Assert.True(isValid);
            Assert.Empty(errors);
        }
    }
}
