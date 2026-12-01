namespace Qaryati.Application.DTOs;

public sealed record GeocodingResultDto(
    string Name,
    decimal Latitude,
    decimal Longitude,
    string? Country,
    string? AdministrativeArea,
    string Provider,
    string Attribution);
