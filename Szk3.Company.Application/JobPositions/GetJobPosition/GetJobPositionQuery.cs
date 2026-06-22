using Szk3.Company.Application.JobPositions.Models;
using MediatR;

namespace Szk3.Company.Application.JobPositions.GetJobPosition;

public sealed record GetJobPositionQuery(int Id) : IRequest<JobPositionDetailsDto>;