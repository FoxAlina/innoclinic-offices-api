using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Queries.GetOfficesList;

public record GetOfficesListQuery : IRequest<BaseResponse<List<OfficeDto>>>;


