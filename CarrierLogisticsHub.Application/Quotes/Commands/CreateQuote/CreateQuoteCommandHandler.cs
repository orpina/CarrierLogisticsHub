using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using CarrierLogisticsHub.Application.Common.Interfaces;
using CarrierLogisticsHub.Application.Common.Models;
using CarrierLogisticsHub.Application.Quotes.DTOs;
using CarrierLogisticsHub.Domain.Entities;
using CarrierLogisticsHub.Domain.Repositories;
using CarrierLogisticsHub.Domain.Services;
using MediatR;

namespace CarrierLogisticsHub.Application.Quotes.Commands.CreateQuote;

/// <summary>
/// Handler for CreateQuoteCommand
/// </summary>
public class CreateQuoteCommandHandler(
    ICarrierRepository carrierRepository,
    IShipmentQuoteRepository quoteRepository,
    IZipCodeValidationService zipValidationService,
    QuotePriceCalculator priceCalculator,
    ICurrentUserService currentUserService,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateQuoteCommand, Result<ShipmentQuoteDto>>
{
    private readonly ICarrierRepository _carrierRepository = carrierRepository;
    private readonly IShipmentQuoteRepository _quoteRepository = quoteRepository;
    private readonly IZipCodeValidationService _zipValidationService = zipValidationService;
    private readonly QuotePriceCalculator _priceCalculator = priceCalculator;
    private readonly ICurrentUserService _currentUserService = currentUserService;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly IMapper _mapper = mapper;

    public async Task<Result<ShipmentQuoteDto>> Handle(CreateQuoteCommand request, CancellationToken cancellationToken)
    {
        var carrier = await _carrierRepository.GetByIdAsync(request.CarrierId, cancellationToken);
        if (carrier == null || !carrier.IsActive)
            return Result<ShipmentQuoteDto>.Failure("Carrier not found or inactive");

        // Validate destination ZIP code with external API
        var zipValidationResult = await _zipValidationService.ValidateZipCodeAsync(request.DestinationZipCode, cancellationToken);
        if (!zipValidationResult.IsValid)
            return Result<ShipmentQuoteDto>.Failure($"Invalid destination ZIP code: {zipValidationResult.Error}");

        var idempotencyKey = GenerateIdempotencyKey(request, _currentUserService.UserId);
        var existingQuote = await _quoteRepository.GetByIdempotencyKeyAsync(idempotencyKey, cancellationToken);
        if (existingQuote != null && existingQuote.CreatedAt > DateTime.UtcNow.AddMinutes(-5))
        {
            return Result<ShipmentQuoteDto>.Success(_mapper.Map<ShipmentQuoteDto>(existingQuote));
        }

        var totalCost = QuotePriceCalculator.CalculateTotalCost(carrier.BaseRate, request.Weight);

        var quote = new ShipmentQuote
        {
            Id = Guid.NewGuid(),
            CarrierId = request.CarrierId,
            OriginZipCode = request.OriginZipCode,
            DestinationZipCode = request.DestinationZipCode,
            Weight = request.Weight,
            TotalCost = totalCost,
            IdempotencyKey = idempotencyKey,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = _currentUserService.UserId
        };

        await _quoteRepository.AddAsync(quote, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        quote = await _quoteRepository.GetByIdAsync(quote.Id, cancellationToken);

        var dto = _mapper.Map<ShipmentQuoteDto>(quote);
        return Result<ShipmentQuoteDto>.Success(dto);
    }

    private static string GenerateIdempotencyKey(CreateQuoteCommand request, string userId)
    {
        var data = $"{request.OriginZipCode}|{request.DestinationZipCode}|{request.Weight}|{request.CarrierId}|{userId}";
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(data));
        return Convert.ToBase64String(hash);
    }
}
