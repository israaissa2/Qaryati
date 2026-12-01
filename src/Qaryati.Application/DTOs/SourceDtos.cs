namespace Qaryati.Application.DTOs;

public sealed record SourceDto(
    Guid Id,
    string Title,
    string? Publisher,
    string? Url,
    string? ReferenceDetails,
    DateOnly? PublishedDate,
    Guid Version);

public sealed record CreateSourceRequest(
    string Title,
    string? Publisher,
    string? Url,
    string? ReferenceDetails,
    DateOnly? PublishedDate);

public sealed record UpdateSourceRequest(
    string Title,
    string? Publisher,
    string? Url,
    string? ReferenceDetails,
    DateOnly? PublishedDate,
    Guid Version);
