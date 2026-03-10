using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using InnoclinicOffices.Domain.Exceptions;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.EditOffice;

public class EditOfficeCommandHandler : IRequestHandler<EditOfficeCommand, BaseResponse<OfficeDto>>
{
    protected readonly IOfficeRepository _officeRepository;

    public EditOfficeCommandHandler(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<OfficeDto>> Handle(EditOfficeCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<OfficeDto>();

        try
        {
            var office = await _officeRepository.GetByIdAsync(request.Id);

            if (office == null)
                throw new OfficeDoesNotExistException();

            office.Name = request.OfficeProfileDto.Name != null ? request.OfficeProfileDto.Name : office.Name;
            office.Address = request.OfficeProfileDto.Address != null ? request.OfficeProfileDto.Address : office.Address;
            office.PhoneNumber = request.OfficeProfileDto.PhoneNumber != null ? request.OfficeProfileDto.PhoneNumber : office.PhoneNumber;
            office.Status = request.OfficeProfileDto.Status != null ? (bool)request.OfficeProfileDto.Status : office.Status;

            _officeRepository.Update(office);
            await _officeRepository.SaveAsync();

            response.Data = new OfficeDto(office.Name, office.Address, office.Status, office.PhoneNumber, office.Id, office.CreateDateTime);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Office was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
