using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using InnoclinicOffices.Domain.Exceptions;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Queries.GetOfficesList;

public class GetOfficesListQueryHandler : IRequestHandler<GetOfficesListQuery, BaseResponse<List<OfficeDto>>>
{
    protected readonly IOfficeRepository _officeRepository;

    public GetOfficesListQueryHandler(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<List<OfficeDto>>> Handle(GetOfficesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<OfficeDto>>();

        try
        {
            var officeList = await _officeRepository.GetAllAsync();

            if (officeList == null)
            {
                throw new DomainException("Offices info was not found.");
            }

            List<OfficeDto> officesDtos = new List<OfficeDto>();

            foreach (var office in officeList)
            {
                officesDtos.Add(new OfficeDto(
                    office.Name,
                    office.Address,
                    office.Status,
                    office.PhoneNumber,
                    office.Id,
                    office.CreateDateTime));
            }

            response.Data = officesDtos;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Offices info was found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
