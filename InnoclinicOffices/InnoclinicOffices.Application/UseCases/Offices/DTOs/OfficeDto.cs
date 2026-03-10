namespace InnoclinicOffices.Application.UseCases.Offices.DTOs;

public record OfficeDto
(
    Guid OfficeId,
    string Name,
    string Address,
    bool Status,
    string PhoneNumber,
    DateTimeOffset CreateDateTime
);
