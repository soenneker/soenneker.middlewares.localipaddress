using Microsoft.AspNetCore.Http;
using Soenneker.Middlewares.LocalIpAddress.Abstract;
using System.Net;
using System.Threading.Tasks;

namespace Soenneker.Middlewares.LocalIpAddress;

/// <inheritdoc cref="ILocalIpAddressMiddleware" />
public sealed class LocalIpAddressMiddleware : ILocalIpAddressMiddleware
{
    private readonly RequestDelegate _next;

    public LocalIpAddressMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public Task Invoke(HttpContext httpContext)
    {
        ConnectionInfo connection = httpContext.Connection;
        connection.LocalIpAddress = IPAddress.Loopback;
        connection.RemoteIpAddress = IPAddress.Loopback;

        return _next(httpContext);
    }
}
