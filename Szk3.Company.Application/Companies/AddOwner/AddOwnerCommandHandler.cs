using Szk3.Company.Domain.Entities.Company;
using Szk3.Company.Application.Common;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Szk3.Company.Application.Companies.AddOwner;

public sealed class AddOwnerCommandHandler : IRequestHandler <AddOwnerCommand, int>
{
    private readonly ICompanyContext _companyContext;
    public AddOwnerCommandHandler(ICompanyContext companyContext) {
        _companyContext = companyContext;
    }
    public async Task <int> Handle(AddOwnerCommand command, CancellationToken cancellationToken) {
        var company = await _companyContext.Companies.FirstOrDefaultAsync(x => x.Id == command.CompanyId);
        if (company == null) {
            throw new InvalidOperationException($"Państwo z identyfikatorem '{command.CompanyId}' nie istnieje.");
        }
        var ownerExists = company.Owners.Any(x => x.FullName.ToLower() == command.FullName.ToLower());
        if (ownerExists) {
            throw new InvalidOperationException(
                $"Miasto o nazwie '{command.FullName}' już istnieje w państwie „'{command.FullName}'”."
            );
        }
        var owner = new CompanyOwner(command.FullName, command.PhoneNumber, command.Email);
        company.AddOwner(owner);
        await _companyContext.SaveChangesAsync(cancellationToken);
        var addedOwner = company.Owners.Last();
        return addedOwner.Id;
    }
}