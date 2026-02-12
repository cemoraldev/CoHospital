using CoHospital.Application.Patients.Dtos;
using MediatR;

namespace CoHospital.Application.Patients.Queries;

public sealed record GetPatientByTcQuery(string TcNo) : IRequest<PatientDto?>;
