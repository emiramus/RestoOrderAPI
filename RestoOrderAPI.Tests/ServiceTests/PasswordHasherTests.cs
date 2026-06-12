using RestoOrderAPI.Application.Services;
using Xunit;

namespace RestoOrderAPI.Tests.ServiceTests;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_ShouldReturnValue()
    {
        var hash =
            PasswordHasher.Hash("123456");

        Assert.False(
            string.IsNullOrWhiteSpace(hash));
    }

    [Fact]
    public void SamePassword_ShouldGenerateSameHash()
    {
        var hash1 =
            PasswordHasher.Hash("123456");

        var hash2 =
            PasswordHasher.Hash("123456");

        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void DifferentPasswords_ShouldGenerateDifferentHashes()
    {
        var hash1 =
            PasswordHasher.Hash("123456");

        var hash2 =
            PasswordHasher.Hash("abcdef");

        Assert.NotEqual(hash1, hash2);
    }
}