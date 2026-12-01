namespace Qaryati.Application.DTOs;

public sealed record GovernorateDto(
    Guid Id,
    string NameAr,
    string NameEn,
    Guid Version);

public sealed record CreateGovernorateRequest(
    string NameAr,
    string NameEn);

public sealed record UpdateGovernorateRequest(
    string NameAr,
    string NameEn,
    Guid Version);
