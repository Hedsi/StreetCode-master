using Streetcode.WebApi.Configuration;
using Xunit;

namespace Streetcode.XUnitTest.Configuration;

public class RecurringJobsOptionsValidatorTests
{
    private readonly RecurringJobsOptionsValidator validator = new();

    [Fact]
    public void Validate_WhenAllSchedulesAreConfigured_ReturnsSuccess()
    {
        var options = new RecurringJobsOptions
        {
            AudioCleaningFrequency = "0 3 * * *",
            ImageCleaningFrequency = "0 4 * * *",
        };

        var result = this.validator.Validate(null, options);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_WhenAudioScheduleIsMissing_ReturnsFailure()
    {
        var options = new RecurringJobsOptions
        {
            ImageCleaningFrequency = "0 4 * * *",
        };

        var result = this.validator.Validate(null, options);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Failures, failure => failure.Contains("AudioCleaningFrequency"));
    }

    [Fact]
    public void Validate_WhenImageScheduleIsMissing_ReturnsFailure()
    {
        var options = new RecurringJobsOptions
        {
            AudioCleaningFrequency = "0 3 * * *",
        };

        var result = this.validator.Validate(null, options);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Failures, failure => failure.Contains("ImageCleaningFrequency"));
    }
}
