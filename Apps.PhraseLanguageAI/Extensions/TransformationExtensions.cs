using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Filters.Content;
using Blackbird.Filters.Transformations;

namespace Apps.PhraseLanguageAI.Extensions;

public static class TransformationExtensions
{
    public static CodedContent LoadTarget(this Transformation transformation)
    {
        var loadResult = transformation.Target();
        return !loadResult.Success ? throw new PluginMisconfigurationException(loadResult.Error) : loadResult.Value;
    }
}