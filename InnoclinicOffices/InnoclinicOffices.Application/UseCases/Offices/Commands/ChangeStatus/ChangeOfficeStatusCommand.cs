using InnoclinicOffices.Application.UseCases.AuthAttributes;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.ChangeStatus;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record ChangeOfficeStatusCommand : IRequest<BaseResponse<OfficeDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required ChangeOfficeStatusDto StatusDto { get; init; }
}
