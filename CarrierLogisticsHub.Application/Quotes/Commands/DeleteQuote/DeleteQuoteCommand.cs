using CarrierLogisticsHub.Application.Common.Models;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Commands.DeleteQuote;

public class DeleteQuoteCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
