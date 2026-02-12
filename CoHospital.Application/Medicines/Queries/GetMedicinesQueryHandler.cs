using CoHospital.Application.Common.Interfaces;
using CoHospital.Application.Medicines.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Medicines.Queries;

public sealed class GetMedicinesQueryHandler : IRequestHandler<GetMedicinesQuery, IReadOnlyList<MedicineDto>>
{
    private readonly ICoHospitalDbContext _db;

    public GetMedicinesQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<MedicineDto>> Handle(GetMedicinesQuery request, CancellationToken cancellationToken)
    {
        return await _db.Medicines
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new MedicineDto(
                m.Id,
                m.Name,
                m.Description,
                m.Price
            ))
            .ToListAsync(cancellationToken);
    }
}
