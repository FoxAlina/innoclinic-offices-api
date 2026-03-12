using InnoclinicOffices.Application.UseCases.AuthAttributes;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Queries.GetOffice;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
public record GetOfficeQuery 
(
    Guid Id
): IRequest<BaseResponse<OfficeDto>>;


