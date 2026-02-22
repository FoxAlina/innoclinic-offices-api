namespace InnoclinicOffices.Application.UseCases.Offices.DTOs;

public record OfficeDto
(
    string Address,
    bool Status,
    string PhoneNumber,
    Guid OfficeId,
    DateTimeOffset CreateDateTime
);
