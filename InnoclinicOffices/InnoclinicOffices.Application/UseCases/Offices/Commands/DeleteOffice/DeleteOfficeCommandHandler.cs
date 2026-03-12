using InnoclinicOffices.Application.Interfaces.Repositories;
using InnoclinicOffices.Application.UseCases.Common;
using InnoclinicOffices.Application.UseCases.Offices.DTOs;
using InnoclinicOffices.Domain.Exceptions;
using MediatR;

namespace InnoclinicOffices.Application.UseCases.Offices.Commands.DeleteOffice;

public class DeleteOfficeCommandHandler : IRequestHandler<DeleteOfficeCommand, BaseResponse<OfficeDto>>
{
    protected readonly IOfficeRepository _officeRepository;

    public DeleteOfficeCommandHandler(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<OfficeDto>> Handle(DeleteOfficeCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<OfficeDto>();

        try
        {
            var office = await _officeRepository.GetByIdAsync(request.Id);

            if (office == null)
                throw new OfficeDoesNotExistException();

            await _officeRepository.DeleteAsync(request.Id);
            await _officeRepository.SaveAsync();

            office = await _officeRepository.GetByIdAsync(request.Id);

            if (office is null)
            {
                response.Succcess = true;
                response.Message = "Office was deleted successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
