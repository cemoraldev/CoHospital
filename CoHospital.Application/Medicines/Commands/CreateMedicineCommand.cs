using MediatR;

namespace CoHospital.Application.Medicines.Commands;

public sealed record CreateMedicineCommand(
    string Name,
    string Description,
    decimal Price
) : IRequest<int>;
