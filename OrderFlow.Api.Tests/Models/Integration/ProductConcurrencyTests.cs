using Microsoft.EntityFrameworkCore;
using OrderFlow.Api.Models;
using OrderFlow.Api.Tests.Infrastructure;

namespace OrderFlow.Api.Tests.Models.Integration
{
    public class ProductConcurrencyTests : DatabaseTestBase
    {
        [Fact]
        public async Task SaveChangesAsync_ProductChangedByAnotherContext_ThrowsDbUpdateConcurrencyException()
        {
            int productId;
            {
                using var context = CreateContext();
                var product = new Product("testProduct", 10, 50);
                await context.Products.AddAsync(product);
                await context.SaveChangesAsync();
                productId = product.Id;
            }

            {
                using var contextA = CreateContext();
                using var contextB = CreateContext();

                var productA = await contextA.Products.SingleAsync(p => p.Id == productId);
                var productB = await contextB.Products.SingleAsync(p => p.Id == productId);

                productB.ChangePrice(60);
                await contextB.SaveChangesAsync();

                productA.ChangePrice(70);
                await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => contextA.SaveChangesAsync());
            }

            {
                using var verifyContext = CreateContext();
                var product = await verifyContext.Products.SingleAsync(p => p.Id == productId);

                Assert.Equal(60, product.ProductPrice);
            }
        }
    }
}