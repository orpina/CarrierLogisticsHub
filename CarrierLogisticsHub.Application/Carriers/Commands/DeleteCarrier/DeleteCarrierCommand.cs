using CarrierLogisticsHub.Application.Common.Models;
using MediatR;

namespace CarrierLogisticsHub.Application.Carriers.Commands.DeleteCarrier;

public class DeleteCarrierCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
