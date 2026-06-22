using Szk3.Country.Application.Common;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Szk3.Country.Application.Country.AddCity {
    public sealed class AddCityCommandHandler: IRequestHandler<AddCityCommand, int> {
        private readonly ICountryContext _countryContext;
        public AddCityCommandHandler(ICountryContext countryContext) {
            _countryContext = countryContext;
        }
        public async Task<int> Handle(AddCityCommand request, CancellationToken cancellationToken) {
            var country = await _countryContext.Countries.FirstOrDefaultAsync(
                x => x.Id == request.CountryId, cancellationToken
            );
            if (country is null) {
                throw new InvalidOperationException(
                    $"Państwo z identyfikatorem '{request.CountryId}' nie istnieje."
                );
            }
            var cityName = request.Name.Trim();
            var cityExists = country.Cities.Any(x => x.Name.ToLower() == cityName.ToLower());
            if (cityExists) {
                throw new InvalidOperationException(
                    $"Miasto o nazwie '{request.Name}' już istnieje w państwie „'{country.Name}'”."
                );
            }
            country.AddCity(cityName, request.IsActive);
            await _countryContext.SaveChangesAsync(cancellationToken);
            var addedCity = country.Cities.Last();
            return addedCity.Id;
        }
    }
}