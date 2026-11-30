using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using OrderFlow.Api.Exceptions;

namespace OrderFlow.Api.Tests.Exceptions
{
    public class GlobalExceptionHandlerTests
    {
        [Fact]
        public async Task TryHandleAsync_ConcurrencyException_Returns409()
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Response.Body = new MemoryStream();
            var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

            var handled = await handler.TryHandleAsync(httpContext, new DbUpdateConcurrencyException(), CancellationToken.None);

            Assert.True(handled);
            Assert.Equal(StatusCodes.Status409Conflict, httpContext.Response.StatusCode);
        }
    }
}
