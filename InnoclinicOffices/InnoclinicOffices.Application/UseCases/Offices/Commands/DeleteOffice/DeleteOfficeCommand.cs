using InnoclinicOffices.Application.UseCases.AuthAttributes;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.DeleteOffice;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record DeleteOfficeCommand : IRequest<BaseResponse<OfficeDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
} 
