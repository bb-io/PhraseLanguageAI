using Apps.Appname.Actions;
using Apps.PhraseLanguageAI.Models.Request;
using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.Sdk.Common.Invocation;
using Tests.PhraseLanguageAI.Base;

namespace Tests.PhraseLanguageAI;

[TestClass]
public class TranslateTests : TestBaseMultipleConnections
{
    [TestMethod, TargetConnections]
    public async Task TranslateText_IsSuccess(InvocationContext invocationContext)
    {
        var actions = new TranslateActions(invocationContext, FileManager);

        var response = await actions.TranslateText(new TranslateTextInput { TargetLanguage = "es", Text="Hello my dear friend how are you? This is a text that should be longer than 50 characters."});

        Console.WriteLine($"{response.SourceLang} - {response.TargetLang} - {response.TranslatedText}");
        Assert.IsNotNull(response);
    }

    [TestMethod, TargetConnections]
    public async Task UploadFileGeneric_IsSuccess(InvocationContext invocationContext)
    {
        var actions = new TranslateActions(invocationContext, FileManager);
        var fileInput = new TranslateFileInput
        {
            SourceLang = "en",
            TargetLanguage = "es",
            File = new FileReference
            {
                Name = "test.txt"
            }
        };

        var response = await actions.UploadFileForTranslation(fileInput, "QUALITY_ESTIMATION", null);

        Console.WriteLine($"{response.Uid} - {response.Actions} - ");
        Assert.IsNotNull(response);
    }

    [TestMethod, TargetConnections]
    public async Task GetFileStatus_IsSuccess(InvocationContext invocationContext)
    {
        var actions = new TranslateActions(invocationContext, FileManager);

        var response = await actions.GetFileTranslationStatus("n4z039HevEn3kGcQl01f3t");

        Console.WriteLine($"{response.Uid} - {response.Actions} - ");
        Assert.IsNotNull(response);
    }

    [TestMethod, TargetConnections]
    public async Task DownloadFile_IsSuccess(InvocationContext invocationContext)
    {
        var actions = new TranslateActions(invocationContext, FileManager);

        var response = await actions.DownloadFileTranslation("9S0QGXC6ANkz42EI4OnqC0", "MT_GENERIC_PRETRANSLATE", "es", "test.html");
        Assert.IsNotNull(response);
    }
    
    [TestMethod, TargetConnections]
    public async Task TranslateFileGenericPretranslate_BbTranslationStrategy_DoesNotTranslateSpanStyles(InvocationContext invocationContext)
    {
        // Arrange
        var actions = new TranslateActions(invocationContext, FileManager);
        var fileInput = new TranslateFileInput
        {
            SourceLang = "en_us",
            TargetLanguage = "uk_ua",
            FileTranslationStrategy = "blackbird",
            OutputFileHandling = "original",
            File = new FileReference { Name = "hallucination.html" }
        };
        var transMemory = new TransMemoriesConfig { };

        // Act
        var response = await actions.TranslateFileGenericPretranslate(fileInput, transMemory);

        // Assert
        string html = FileManager.ReadOutputText(response.File.Name);
        StringAssert.Contains(html, "<span style=\"color: #ff4c00;\"><span style=\"font-size: 18px;\">");
        Assert.IsFalse(html.Contains("In this Article:"));
    }
    
    [TestMethod, TargetConnections]
    public async Task TranslateFileGenericPretranslate_BbTranslationStrategy_IsSuccess(InvocationContext invocationContext)
    {
        // Arrange
        var actions = new TranslateActions(invocationContext, FileManager);
        var fileInput = new TranslateFileInput
        {
            SourceLang = "en_us",
            TargetLanguage = "uk_ua",
            FileTranslationStrategy = "blackbird",
            OutputFileHandling = "original",
            File = new FileReference { Name = "test.docx" }
        };
        var transMemory = new TransMemoriesConfig { };

        // Act
        var response = await actions.TranslateFileGenericPretranslate(fileInput, transMemory);

        // Assert
        Assert.IsNotNull(response);
    }
    
    [TestMethod, TargetConnections]
    public async Task TranslateFileGenericPretranslate_PlaiTranslationStrategy_IsSuccess(InvocationContext invocationContext)
    {
        // Arrange
        var actions = new TranslateActions(invocationContext, FileManager);
        var fileInput = new TranslateFileInput
        {
            SourceLang = "en_us",
            TargetLanguage = "uk_ua",
            FileTranslationStrategy = "plai",
            OutputFileHandling = "original",
            File = new FileReference { Name = "test.docx" },
        };
        var transMemory = new TransMemoriesConfig { };

        // Act
        var response = await actions.TranslateFileGenericPretranslate(fileInput, transMemory);

        // Assert
        Assert.IsNotNull(response);
    }

    [TestMethod, TargetConnections]
    public async Task GetFileScore_IsSuccess(InvocationContext invocationContext)
    {
        var actions = new TranslateActions(invocationContext, FileManager);
        var fileInput = new TranslateWithQualityRequest
        {
            SourceLang = "en",
            TargetLanguage = "ja",
            File = new FileReference
            {
                Name = "Test_Presentation.pptx"
            },
            Uid= "EQ2crGLUrRpq4Ju0syVpS2"
        };

        var response = await actions.TranslateFileWithQualityEstimation(fileInput, new TransMemoriesConfig { TransMemoryUid= "N0EEJJ5GIGgqiqEvkrzso3" });

        Console.WriteLine($"{response.Uid} - {response.Score}");
        Assert.IsNotNull(response);
    }
}
