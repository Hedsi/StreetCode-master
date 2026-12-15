using Moq;
using Streetcode.BLL.Interfaces.Logging;
using Streetcode.BLL.Services.ImageComparator;
using Xunit;

namespace Streetcode.XUnitTest.Services.ImageHashGenerator;

public class ImageHashGeneratorTests
{
    [Fact]
    public void GenerateImageHash_ValidBase64()
    {
        string base64 = "iVBORw0KGgoAAAANSUhEUgAAAAoAAAAKCAYAAACNMs+9AAAADklEQVR4nGNgGAWDEwAAAZoAAR2CVqgAAAAASUVORK5CYII=";
        var logger = new Mock<ILoggerService>();
        var hashGenerator = new ImageHashGeneratorService(logger.Object);

        ulong hash = hashGenerator.GenerateImageHash(base64);

        Assert.True(hash >= 0);
        logger.Verify(x => x.LogError(It.IsAny<object>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void GenerateImageHash_InvalidBase64_LogsErrorAndReturnsZero()
    {
        string base64 = "invalid_base64";
        var logger = new Mock<ILoggerService>();
        var hashGenerator = new ImageHashGeneratorService(logger.Object);

        ulong hash = hashGenerator.GenerateImageHash(base64);

        Assert.Equal(0UL, hash);
        logger.Verify(
            x => x.LogError(It.IsAny<FormatException>(), "Failed to generate image hash."),
            Times.Once);
    }

    [Fact]
    public void GenerateImageHash_EmptyBase64_ReturnsZeroWithoutLogging()
    {
        var logger = new Mock<ILoggerService>();
        var hashGenerator = new ImageHashGeneratorService(logger.Object);

        ulong hash = hashGenerator.GenerateImageHash(string.Empty);

        Assert.Equal(0UL, hash);
        logger.Verify(x => x.LogError(It.IsAny<object>(), It.IsAny<string>()), Times.Never);
    }
}
