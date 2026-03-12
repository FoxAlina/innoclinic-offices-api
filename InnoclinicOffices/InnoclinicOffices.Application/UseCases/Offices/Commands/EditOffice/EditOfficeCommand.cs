using InnoclinicOffices.Application.UseCases.AuthAttributes;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.EditOffice;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record EditOfficeCommand : IRequest<BaseResponse<OfficeDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required EditOfficeProfileDto OfficeProfileDto { get; init; }
}
