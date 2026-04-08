namespace FreightDispatch.Application.DTOs;

public record DriverPaymentSummaryDto(Guid DriverId, decimal NextFridayAmount);
public record OwnerFinancialReportDto(Guid OwnerId, decimal CurrentBalance, decimal NegativeBalance);
public record BrokerCollectionDto(Guid BrokerId, string BrokerName, decimal TotalDue);
