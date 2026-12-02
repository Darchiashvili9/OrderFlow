using OrderFlow.Api.Exceptions;
using OrderFlow.Api.Models;

namespace OrderFlow.Api.Tests.Models
{
    public class CustomerTests
    {
        private const string ValidName = "Ana";
        private const string ValidAddress = "Street 1";
        private const string ValidEmail = "a@b.de";

        // ---------- Name ----------

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_EmptyOrWhitespaceName_ThrowsValidationException(string name)
        {
            Assert.Throws<ValidationException>(() => new Customer(name, ValidAddress, ValidEmail));
        }

        [Fact]
        public void Constructor_NameLongerThan150_ThrowsValidationException()
        {
            var name = new string('f', 151);
            Assert.Throws<ValidationException>(() => new Customer(name, ValidAddress, ValidEmail));
        }

        [Fact]
        public void Constructor_NameWithExactly150Characters_DoesNotThrow()
        {
            var name = new string('f', 150);
            var customer = new Customer(name, ValidAddress, ValidEmail);
            Assert.Equal(name, customer.Name);
        }

        // ---------- Address ----------

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("   ")]
        public void Constructor_EmptyOrWhitespaceAddress_ThrowsValidationException(string address)
        {
            Assert.Throws<ValidationException>(() => new Customer(ValidName, address, ValidEmail));
        }

        [Fact]
        public void Constructor_AddressLongerThan200_ThrowsValidationException()
        {
            var address = new string('f', 201);
            Assert.Throws<ValidationException>(() => new Customer(ValidName, address, ValidEmail));
        }

        [Fact]
        public void Constructor_AddressWithExactly200Characters_DoesNotThrow()
        {
            var address = new string('f', 200);
            var customer = new Customer(ValidName, address, ValidEmail);
            Assert.Equal(address, customer.Address);
        }

        // ---------- Email ----------

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("abc")]
        [InlineData("a@")]
        [InlineData("@b.de")]
        public void Constructor_InvalidEmailFormat_ThrowsValidationException(string email)
        {
            Assert.Throws<ValidationException>(() => new Customer(ValidName, ValidAddress, email));
        }

        [Fact]
        public void Constructor_EmailLongerThan200_ThrowsValidationException()
        {
            var email = new string('a', 196) + "@b.de";   // 201 characters, valid format
            Assert.Throws<ValidationException>(() => new Customer(ValidName, ValidAddress, email));
        }

        [Fact]
        public void Constructor_EmailWithExactly200Characters_DoesNotThrow()
        {
            var email = new string('a', 195) + "@b.de";   // exactly 200 characters
            var customer = new Customer(ValidName, ValidAddress, email);
            Assert.Equal(email, customer.Email);
        }

        // ---------- Valid input ----------

        [Fact]
        public void Constructor_ValidInput_SetsProperties()
        {
            var customer = new Customer(ValidName, ValidAddress, ValidEmail);

            Assert.Equal(ValidName, customer.Name);
            Assert.Equal(ValidAddress, customer.Address);
            Assert.Equal(ValidEmail, customer.Email);
        }
    }
}