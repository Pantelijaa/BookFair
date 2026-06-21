using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IServiceAppointmentService
    {
        ScheduleAppointmentResultDto ScheduleAppointment(ServiceAppointmentDto dto);
        List<ServiceAppointmentDto> GetAppointmentsForCoordinator(long coordinatorId);
        int GetAppointmentsCount(long coordinatorId);
        ServiceAppointmentDto GetById(long id);
    }
}
