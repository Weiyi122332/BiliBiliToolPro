using System.Runtime.Loader;
using FluentAssertions;
using Ray.BiliBiliTool.Agent.Extensions;
using Ray.BiliBiliTool.Infrastructure;
using Xunit;

namespace Ray.BiliBiliTool.Agent.UnitTests;

public class PanelUrlAndLogRedactionTests
{
    [Theory]
    [InlineData(null, "http://127.0.0.1:5700", "http://127.0.0.1:5700")]
    [InlineData("", "http://127.0.0.1:5700", "http://127.0.0.1:5700")]
    [InlineData("localhost:5700", "http://127.0.0.1:5700", "http://localhost:5700")]
    [InlineData("127.0.0.1:5600", "http://127.0.0.1:5700", "http://127.0.0.1:5600")]
    [InlineData("https://ql.example.com", "http://127.0.0.1:5700", "https://ql.example.com")]
    public void NormalizePanelUrl_HandlesMissingSchemeAndDefaults(
        string? configured,
        string fallback,
        string expected
    )
    {
        ServiceCollectionExtension.NormalizePanelUrl(configured, fallback).Should().Be(expected);
    }

    [Fact]
    public void Mask_RedactsCookieAndQueryCredentials()
    {
        string raw =
            "SESSDATA=secret_sess; bili_jct=secret_csrf; DedeUserID=123456; sid=abc&access_key=my_ak";
        string masked = ServiceCollectionExtension.Mask(raw);

        masked.Should().NotContain("secret_sess");
        masked.Should().NotContain("secret_csrf");
        masked.Should().NotContain("123456");
        masked.Should().NotContain("my_ak");
        masked.Should().Contain("SESSDATA=***");
        masked.Should().Contain("bili_jct=***");
        masked.Should().Contain("DedeUserID=***");
        masked.Should().Contain("access_key=***");
    }

    [Fact]
    public void AssemblyCompatibilityResolver_ResolvesRayInfrastructure()
    {
        var resolved = AssemblyCompatibilityResolver.ResolveRayInfrastructure(
            AssemblyLoadContext.Default,
            new System.Reflection.AssemblyName("Ray.Infrastructure, Version=0.0.26.0")
        );

        resolved.Should().NotBeNull();
        resolved!.GetName().Name.Should().Be("Ray.Infrastructure");
    }
}
