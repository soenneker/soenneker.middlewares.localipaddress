using Soenneker.Tests.HostedUnit;

namespace Soenneker.Middlewares.LocalIpAddress.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class LocalIpAddressMiddlewareTests : HostedUnitTest
{
    public LocalIpAddressMiddlewareTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }

    [Test]
    public async System.Threading.Tasks.Task Next_handler_sees_both_loopback_addresses()
    {
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext();
        var middleware = new LocalIpAddressMiddleware(current =>
        {
            if (!System.Net.IPAddress.Loopback.Equals(current.Connection.LocalIpAddress) ||
                !System.Net.IPAddress.Loopback.Equals(current.Connection.RemoteIpAddress))
                throw new System.InvalidOperationException();
            return System.Threading.Tasks.Task.CompletedTask;
        });
        await middleware.Invoke(context);
    }
}
