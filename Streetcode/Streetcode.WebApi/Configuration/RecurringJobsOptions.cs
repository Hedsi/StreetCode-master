namespace Streetcode.WebApi.Configuration;

/// <summary>
/// Contains schedules for recurring background jobs.
/// </summary>
public class RecurringJobsOptions
{
    public const string SectionName = "RecurringJobs";

    public string AudioCleaningFrequency { get; set; } = string.Empty;

    public string ImageCleaningFrequency { get; set; } = string.Empty;
}
