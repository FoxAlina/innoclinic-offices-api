using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using InnoclinicOffices.Domain.Entities;
using InnoclinicOffices.Domain.Exceptions;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.CreateOffice;

public class CreateOfficeCommandHandler : IRequestHandler<CreateOfficeCommand, BaseResponse<OfficeDto>>
{
    protected readonly IOfficeRepository _officeRepository;

    public CreateOfficeCommandHandler(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<OfficeDto>> Handle(CreateOfficeCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<OfficeDto>();

        try
        {
            var office = await _officeRepository.GetByAddressAsync(request.Address);

            if (office != null)
                throw new OfficeAlreadyExistsException();

            office = new Office { 
                Name = request.Name,
                Address = request.Address,
                PhoneNumber = request.PhoneNumber,
                Status = request.Status
            };

            _officeRepository.Insert(office);
            await _officeRepository.SaveAsync();

            response.Data = new OfficeDto(office.Id, office.Name, office.Address, office.Status, office.PhoneNumber, office.CreateDateTime);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Office was created successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
