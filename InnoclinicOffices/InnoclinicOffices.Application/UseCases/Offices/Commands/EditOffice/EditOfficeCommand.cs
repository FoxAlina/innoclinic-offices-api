using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.EditOffice;

public record EditOfficeCommand : IRequest<BaseResponse<OfficeDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required EditOfficeProfileDto OfficeProfileDto { get; init; }
}
