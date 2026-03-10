namespace InnoclinicOffices.Application.UseCases.Offices.DTOs;

public record EditOfficeProfileDto
(
    string? Name,
    string? Address,
    string? PhoneNumber,
    bool? Status
);
