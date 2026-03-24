using System.Text.Json.Serialization;

namespace DoliTime.Client.Models;

public class DolibarrTimeSpent
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("fk_task")]
    public string TaskId { get; set; } = string.Empty;

    [JsonPropertyName("timespent_date")]
    public string Date { get; set; } = string.Empty;

    [JsonPropertyName("timespent_duration")]
    public long DurationSeconds { get; set; }

    [JsonPropertyName("timespent_note")]
    public string Note { get; set; } = string.Empty;

    [JsonPropertyName("fk_user")]
    public string? UserId { get; set; }
}
