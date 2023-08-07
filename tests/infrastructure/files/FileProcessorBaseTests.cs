using Microsoft.Extensions.Logging;
using Moq;

namespace Codex.Infrastructure.Files;
public class FileProcessorTests
{
    [Fact]
    public void ProcessFile_IgnoreDuplicateLines_LogsDuplicatedLines()
    {
        // Arrange
        var loggerMock = new Mock<ILogger>(MockBehavior.Strict);
        loggerMock.Setup(x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.IsAny<It.IsAnyType>(),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()
            )
        );
        var readerMock = new Mock<StreamReader>(new MemoryStream());
        readerMock.SetupSequence(r => r.ReadLine())
                  .Returns("Line 1")
                  .Returns("Line 2")
                  .Returns("Line 1") // Duplicated line
                  .Returns((string)null); // End of stream

        var fileProcessor = new FileProcessor(loggerMock.Object);
        
        // Act
        var result = fileProcessor.ProcessFile("testFile.txt", readerMock.Object, true);
        
        // Assert
        Assert.Equal(3, result.TotalLines);
        Assert.Equal(2, result.TotalProcessedLines);
    }
}

public class FileProcessor : FileProcessorBase
{

    public FileProcessor(ILogger logger)
    :base(logger)
    {
    }

    protected override void ProcessLine(string line)
    {

    }
}