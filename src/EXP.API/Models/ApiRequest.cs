using System.ComponentModel.DataAnnotations;

namespace EXP.API.Models;

public class ApiRequest
{
    [Required]
    public string OperationType { get; set; } = string.Empty;

    public string? DataId { get; set; }

    public Dictionary<string, object>? Payload { get; set; }

    public string? CorrelationId { get; set; } = Guid.NewGuid().ToString();

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
}

public class ProcessDataRequest : ApiRequest
{
    [Required]
    public string DataType { get; set; } = string.Empty;

    public string? BlobReference { get; set; }

    public bool PersistToBlob { get; set; } = false;
}
