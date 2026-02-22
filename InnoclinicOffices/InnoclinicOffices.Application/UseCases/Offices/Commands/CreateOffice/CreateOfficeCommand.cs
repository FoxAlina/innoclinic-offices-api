using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.CreateOffice;

public record CreateOfficeCommand
    (
        string Name,
        string Address,
        string PhoneNumber
    ) : IRequest<BaseResponse<OfficeDto>>;
