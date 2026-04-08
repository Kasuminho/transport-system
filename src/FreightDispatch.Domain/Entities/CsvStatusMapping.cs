using FreightDispatch.Domain.Enums;

namespace FreightDispatch.Domain.Entities;

public class CsvStatusMapping
{
    public int Id { get; set; }
    public string CsvValue { get; set; } = string.Empty;
    public LoadStatus DomainStatus { get; set; }
    public DateTime MappedAt { get; set; }
    public string MappedBy { get; set; } = string.Empty;
}
