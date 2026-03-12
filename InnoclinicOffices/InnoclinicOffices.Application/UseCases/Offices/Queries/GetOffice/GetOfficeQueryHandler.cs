using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using InnoclinicOffices.Domain.Exceptions;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Queries.GetOffice;

public class GetOfficeQueryHandler : IRequestHandler<GetOfficeQuery, BaseResponse<OfficeDto>>
{
    protected readonly IOfficeRepository _officeRepository;

    public GetOfficeQueryHandler(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<OfficeDto>> Handle(GetOfficeQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<OfficeDto>();

        try
        {
            var office = await _officeRepository.GetByIdAsync(request.Id);

            if (office == null)
            {
                throw new DomainException("Office was not found.");
            }

            response.Data = new OfficeDto(
                office.Id,
                office.Name,
                office.Address,
                office.Status,
                office.PhoneNumber,
                office.CreateDateTime);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Office was found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
