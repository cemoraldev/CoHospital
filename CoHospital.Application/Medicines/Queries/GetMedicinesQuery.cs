using CoHospital.Application.Medicines.Dtos;
using MediatR;

namespace CoHospital.Application.Medicines.Queries;

public sealed record GetMedicinesQuery() : IRequest<IReadOnlyList<MedicineDto>>;
