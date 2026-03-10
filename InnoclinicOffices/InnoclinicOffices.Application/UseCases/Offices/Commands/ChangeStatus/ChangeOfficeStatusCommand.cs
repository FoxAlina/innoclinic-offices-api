using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.ChangeStatus;

public record ChangeOfficeStatusCommand : IRequest<BaseResponse<OfficeDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required ChangeOfficeStatusDto StatusDto { get; init; }
}
