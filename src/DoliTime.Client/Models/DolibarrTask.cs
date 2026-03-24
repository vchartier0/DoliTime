using System.Text.Json.Serialization;

namespace DoliTime.Client.Models;

public class DolibarrTask
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("ref")]
    public string Ref { get; set; } = string.Empty;

    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    [JsonPropertyName("fk_project")]
    public string ProjectId { get; set; } = string.Empty;

    [JsonPropertyName("progress")]
    public string? Progress { get; set; }

    [JsonPropertyName("duration_effective")]
    public string? DurationEffective { get; set; }

    [JsonPropertyName("planned_workload")]
    public string? PlannedWorkload { get; set; }
}
