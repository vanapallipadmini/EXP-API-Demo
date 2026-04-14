namespace SystemAPI.Models;

public class SystemData
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string DataType { get; set; } = string.Empty;
    public string Status { get; set; } = "Active";
    public Dictionary<string, object>? Metadata { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class SystemDataRequest
{
    public string DataType { get; set; } = string.Empty;
    public Dictionary<string, object>? Payload { get; set; }
    public string? CorrelationId { get; set; }
}

public class SystemDataResponse
{
    public string Id { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public object? Result { get; set; }
    public string? CorrelationId { get; set; }
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
