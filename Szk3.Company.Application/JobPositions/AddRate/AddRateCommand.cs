using Szk3.Company.Domain.Enums;
using MediatR;

namespace Szk3.Company.Application.JobPositions.AddRate;

public sealed record AddRateCommand(
    int      JobPositionId,
    decimal  Amount,
    string   Currency,
    RateType RateType) : IRequest<int> {}