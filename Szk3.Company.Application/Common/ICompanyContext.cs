using Szk3.Company.Domain.Entities.JobPosition;
using Szk3.Common.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Szk3.Company.Application.Common;

public interface ICompanyContext : IQueryContext, IContext {
    DbSet <Szk3.Company.Domain.Entities.Company.Company> Companies {get;}
    DbSet <JobPosition> JobPositions {get;}
}