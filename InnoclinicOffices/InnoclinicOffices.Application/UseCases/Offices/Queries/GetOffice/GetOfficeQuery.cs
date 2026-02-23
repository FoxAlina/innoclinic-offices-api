using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Queries.GetOffice;

public record GetOfficeQuery 
(
    Guid Id
): IRequest<BaseResponse<OfficeDto>>;


