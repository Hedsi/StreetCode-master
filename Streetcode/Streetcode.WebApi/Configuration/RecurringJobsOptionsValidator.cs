using Microsoft.Extensions.Options;

namespace Streetcode.WebApi.Configuration;

/// <summary>
/// Validates required recurring-job schedules during application startup.
/// </summary>
public class RecurringJobsOptionsValidator : IValidateOptions<RecurringJobsOptions>
{
    public ValidateOptionsResult Validate(string? name, RecurringJobsOptions options)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.AudioCleaningFrequency))
        {
            failures.Add($"'{RecurringJobsOptions.SectionName}:AudioCleaningFrequency' must be configured.");
        }

        if (string.IsNullOrWhiteSpace(options.ImageCleaningFrequency))
        {
            failures.Add($"'{RecurringJobsOptions.SectionName}:ImageCleaningFrequency' must be configured.");
        }

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }
}
