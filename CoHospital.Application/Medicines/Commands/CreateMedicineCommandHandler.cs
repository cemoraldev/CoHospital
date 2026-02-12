using CoHospital.Application.Common.Interfaces;
using CoHospital.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Medicines.Commands;

public sealed class CreateMedicineCommandHandler : IRequestHandler<CreateMedicineCommand, int>
{
    private readonly ICoHospitalDbContext _db;

    public CreateMedicineCommandHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<int> Handle(CreateMedicineCommand request, CancellationToken cancellationToken)
    {
        var exists = await _db.Medicines
            .AsNoTracking()
            .AnyAsync(m => m.Name.ToLower() == request.Name.Trim().ToLower(), cancellationToken);

        if (exists)
            throw new InvalidOperationException("Bu ilaç zaten mevcut.");

        var medicine = new Medicine
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price
        };

        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync(cancellationToken);

        return medicine.Id;
    }
}
