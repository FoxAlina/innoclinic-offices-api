using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.ChangeStatus;

public record ChangeOfficeStatusCommand
(
    Guid Id,
    bool Status
): IRequest<BaseResponse<OfficeDto>>;
