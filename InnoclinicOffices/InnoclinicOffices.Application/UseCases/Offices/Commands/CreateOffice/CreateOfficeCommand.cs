using InnoclinicOffices.Application.UseCases.AuthAttributes;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.CreateOffice;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record CreateOfficeCommand
(
    string Name,
    string Address,
    string PhoneNumber,
    bool Status
) : IRequest<BaseResponse<OfficeDto>>;
