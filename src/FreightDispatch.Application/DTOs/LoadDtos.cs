using FreightDispatch.Domain.Enums;

namespace FreightDispatch.Application.DTOs;

public class LoadDetailDto
{
    public Guid Id { get; set; }
    public decimal? DispatcherFee { get; set; }
    public decimal? NetAmount { get; set; }
    public decimal? OwnerBalance { get; set; }
    public decimal? CompanyCommission { get; set; }
    public string? BusinessModel { get; set; }
    public decimal? StructuralDebits { get; set; }
}

public class LoadDiagramDto
{
    public Guid LoadId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal GrossAmount { get; set; }
    public decimal DispatcherFee { get; set; }
    public string BusinessModel { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string DriverProfile { get; set; } = string.Empty;
    public string BrokerName { get; set; } = string.Empty;
    public int BrokerPaymentDays { get; set; }
    public string TruckPlate { get; set; } = string.Empty;
    public string TruckModel { get; set; } = string.Empty;
}
