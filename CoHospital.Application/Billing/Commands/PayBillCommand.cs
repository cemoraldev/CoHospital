using MediatR;

namespace CoHospital.Application.Billing.Commands;

public sealed record PayBillCommand(int BillId) : IRequest;
