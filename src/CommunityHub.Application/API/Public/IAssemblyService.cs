using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IAssemblyService
    {
        List<AssemblyDto> GetAssembliesForManager(long managerId);
        long Schedule(ScheduleAssemblyDto scheduleAssemblyDto);
    }
}
