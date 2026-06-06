using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IAssemblyService
    {
        long Schedule(ScheduleAssemblyDto scheduleAssemblyDto);
    }
}
