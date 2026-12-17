using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Invocation;
using Microsoft.Extensions.Configuration;

namespace Tests.PhraseLanguageAI.Base;

public class TestBase
{
    public static List<InvocationContext> InvocationContexts { get; } = LoadInvocationContexts();
    protected FileManager FileManager { get; } = new();
    protected TestContext? TestContext { get; set; }

    private static List<InvocationContext> LoadInvocationContexts()
    {
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build()
            .GetSection("ConnectionDefinition")
            .GetChildren()
            .Select(section => new InvocationContext
            {
                AuthenticationCredentialsProviders = section
                    .GetChildren()
                    .Select(child => new AuthenticationCredentialsProvider(child.Key, child.Value))
                    .ToList()
            })
            .ToList();
    }
}