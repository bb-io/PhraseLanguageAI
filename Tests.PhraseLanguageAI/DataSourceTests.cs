using Apps.Appname.Handlers;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;
using Newtonsoft.Json;
using Tests.PhraseLanguageAI.Base;

namespace Tests.PhraseLanguageAI;

[TestClass]
public class DataSourceTests : TestBaseMultipleConnections
{
    [TestMethod, TargetConnections]
    public async Task GetDataAsync_Profiles(InvocationContext invocationContext)
    {
        var handler = new LanguageAiProfilesDataHandler(invocationContext);
        var data = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        Console.WriteLine(JsonConvert.SerializeObject(data, Formatting.Indented));
        Assert.AreNotEqual(data.Count(), 0);
    }
}
