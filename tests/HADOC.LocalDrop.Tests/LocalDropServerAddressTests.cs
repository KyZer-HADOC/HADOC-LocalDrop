using System.Net;
using System.Net.Sockets;
using HADOC.LocalDrop.Services;
using Xunit;

namespace HADOC.LocalDrop.Tests;

public sealed class LocalDropServerAddressTests
{
    [Fact]
    public void GetLocalAddresses_ReturnsUniqueUsableIpv4Addresses()
    {
        var server = new LocalDropServer();

        var addresses = server.GetLocalAddresses();

        Assert.Equal(
            addresses.Count,
            addresses.Distinct(StringComparer.OrdinalIgnoreCase).Count());

        foreach (var value in addresses)
        {
            Assert.True(IPAddress.TryParse(value, out var address), $"Invalid IP address: {value}");
            Assert.NotNull(address);
            Assert.Equal(AddressFamily.InterNetwork, address!.AddressFamily);
            Assert.False(IPAddress.IsLoopback(address));
            Assert.False(value.StartsWith("169.254.", StringComparison.Ordinal));
        }
    }
}
