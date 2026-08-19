using Atlas.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;

namespace Atlas.Tests.Security;

public class StartupSecurityGuardTests
{
    [Fact]
    public void Production_rechaza_jwt_de_desarrollo()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Atlas"] = "Host=db;Database=atlas;Username=u;Password=p",
                ["Jwt:Key"] = StartupSecurityGuard.DevPlaceholderJwtKey
            })
            .Build();

        var env = new FakeHostEnvironment { EnvironmentName = Environments.Production };

        Assert.Throws<InvalidOperationException>(() =>
            StartupSecurityGuard.ValidateSecretsOrThrow(config, env));
    }

    [Fact]
    public void Development_acepta_jwt_de_ejemplo()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Atlas"] = "Host=localhost;Database=atlas;Username=atlas;Password=atlas",
                ["Jwt:Key"] = StartupSecurityGuard.DevPlaceholderJwtKey
            })
            .Build();

        var env = new FakeHostEnvironment { EnvironmentName = Environments.Development };

        StartupSecurityGuard.ValidateSecretsOrThrow(config, env);
    }

    private sealed class FakeHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Atlas.Tests";
        public string ContentRootPath { get; set; } = ".";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
