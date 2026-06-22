using Szk3.Country.Application.Common;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Szk3.Country.Application.Country.AddCountry {
    public sealed class CreateCountryCommandHandler : IRequestHandler<CreateCountryCommand, int>     {
        private readonly ICountryContext _countryContext;
        public CreateCountryCommandHandler(ICountryContext countryContext) => _countryContext = countryContext;
        public async Task<int> Handle(CreateCountryCommand request, CancellationToken cancellationToken)
        {
            var existingCountry = await _countryContext.Countries.AnyAsync(x => x.Code == request.Code);
            if (existingCountry)
            {
                throw new InvalidOperationException($"Państwo z kodem '{request.Code}' już istnieje.");
            }
            var country = new Domain.Entities.Countries.Country(request.Name.Trim(), request.Code.Trim().ToUpper(), request.isActive);
            _countryContext.Add(country);
            await _countryContext.SaveChangesAsync(cancellationToken);

            return country.Id;
        }
    }
}
