using CoHospital.Domain.Enums;

namespace CoHospital.Application.Billing.Dtos;

public sealed record BillingDto(int Id, int AppointmentId, decimal TotalAmount, PaymentStatus PaymentStatus, DateTime CreatedAt);
