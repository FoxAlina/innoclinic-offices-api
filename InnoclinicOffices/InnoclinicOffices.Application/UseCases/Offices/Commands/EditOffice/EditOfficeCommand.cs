using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.EditOffice;

public record EditOfficeCommand
(
    Guid Id,
    string? Name,
    string? Address,
    string? PhoneNumber,
    bool? Status
) : IRequest<BaseResponse<OfficeDto>>;
