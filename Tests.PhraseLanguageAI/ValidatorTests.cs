using Apps.Appname.Connections;
using Apps.Appname.Constants;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Invocation;
using Tests.PhraseLanguageAI.Base;

namespace Tests.PhraseLanguageAI;

[TestClass]
public class ConnectionValidatorTests : TestBaseMultipleConnections
{
    [TestMethod, TargetConnections]
    public async Task ValidateConnection_ValidData_ShouldBeSuccessful(InvocationContext context)
    {
        var validator = new ConnectionValidator();

        var result = await validator.ValidateConnection(context.AuthenticationCredentialsProviders, CancellationToken.None);
        Console.WriteLine(result.Message);
        Assert.IsTrue(result.IsValid);
    }
    
    [TestMethod, TargetConnections]
    public async Task ValidateConnection_InvalidData_ShouldFail(InvocationContext context)
    {
        var validator = new ConnectionValidator();
        var newCredentials = context.AuthenticationCredentialsProviders
            .Select(x => new AuthenticationCredentialsProvider(
                x.KeyName,
                x.KeyName is CredsNames.ConnectionType or CredsNames.Url ? x.Value : x.Value + "_incorrect"));

        var result = await validator.ValidateConnection(newCredentials, CancellationToken.None);
        Console.WriteLine(result.Message);
        Assert.IsFalse(result.IsValid);
    }
}