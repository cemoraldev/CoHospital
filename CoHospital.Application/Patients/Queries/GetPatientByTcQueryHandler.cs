using CoHospital.Application.Common.Interfaces;
using CoHospital.Application.Patients.Dtos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CoHospital.Application.Patients.Queries;

public sealed class GetPatientByTcQueryHandler : IRequestHandler<GetPatientByTcQuery, PatientDto?>
{
    private readonly ICoHospitalDbContext _db;

    public GetPatientByTcQueryHandler(ICoHospitalDbContext db)
    {
        _db = db;
    }

    public async Task<PatientDto?> Handle(GetPatientByTcQuery request, CancellationToken cancellationToken)
    {
        var tc = request.TcNo.Trim();

        return await _db.Patients
            .AsNoTracking()
            .Where(p => p.TcNo == tc)
            .Select(p => new PatientDto(
                p.Id,
                p.TcNo,
                p.FullName,
                p.BirthDate,
                p.Gender,
                p.Phone,
                p.Email,
                p.Address
            ))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
