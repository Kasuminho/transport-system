using FreightDispatch.Application.DTOs;
using FreightDispatch.Application.Interfaces;

namespace FreightDispatch.Infrastructure.Services.Firebase;

public class FirebaseEmailAdapter : IEmailAdapter
{
    public Task SendBrokerCollectionEmailAsync(string toEmail, BrokerCollectionDto collection) => Task.CompletedTask;
    public Task SendDriverPaymentSummaryAsync(string toEmail, DriverPaymentSummaryDto summary) => Task.CompletedTask;
    public Task SendOwnerFinancialReportAsync(string toEmail, OwnerFinancialReportDto report) => Task.CompletedTask;
}
