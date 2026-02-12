using CoHospital.Application.Billing.Dtos;
using MediatR;

namespace CoHospital.Application.Billing.Queries;

public sealed record GetPendingBillsQuery() : IRequest<IReadOnlyList<BillingDto>>;
