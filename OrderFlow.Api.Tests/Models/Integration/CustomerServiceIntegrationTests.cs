using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Exceptions;
using OrderFlow.Api.Services;
using OrderFlow.Api.Tests.Infrastructure;

namespace OrderFlow.Api.Tests.Models.Integration
{
    public class CustomerServiceIntegrationTests : DatabaseTestBase
    {
        [Fact]
        public async Task CreateAsync_ValidCustomer_CreatesCustomer()
        {
            int customerId;
            {
                using var context = CreateContext();
                var service = new CustomerService(context);
                var custo = await service.CreateAsync("Name", "a@b.de", "Some Street 1");
                customerId = custo.Id;
            }

            {
                using var verificationContext = CreateContext();
                var customa = await verificationContext.Customers.SingleAsync(p => p.Id == customerId);
                Assert.Equal("Name", customa.Name);
                Assert.Equal("a@b.de", customa.Email);
                Assert.Equal("Some Street 1", customa.Address);
            }
        }

        [Fact]
        public async Task CreateAsync_DuplicateEmail_ThrowsDomainException()
        {
            {
                using var context = CreateContext();
                var service = new CustomerService(context);
                var custo = await service.CreateAsync("Ana", "a@b.de", "Some Street 1");
            }

            {
                using var verificationContext = CreateContext();
                var service = new CustomerService(verificationContext);
                await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync("Bob", "a@b.de", "Some Street 2"));
            }

            {
                using var verificationContext = CreateContext();
                var customa = await verificationContext.Customers.ToListAsync();
                Assert.Single(customa);
                Assert.Equal("Ana", customa[0].Name);
                Assert.Equal("a@b.de", customa[0].Email);
            }
        }
    }
}
