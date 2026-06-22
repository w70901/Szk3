using Szk3.Common.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Szk3.Country.Application.Common;

public interface ICountryContext : IQueryContext, IContext {
    DbSet<Szk3.Country.Domain.Entities.Countries.Country> Countries { get; }
}