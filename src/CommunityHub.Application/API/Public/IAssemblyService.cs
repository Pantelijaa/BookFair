using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Public
{
    public interface IAssemblyService
    {
        // Vraća skupštine za određenu zgradu, sa informacijom da li je
        // OVAJ stan (apartmentNumber) prijavio prisustvo
        List<AssemblyDto> GetAssembliesForBuilding(long buildingId, int apartmentNumber);
        List<AssemblyDto> GetAssembliesForBuildingInRange(long buidlingId, DateTime startDate,  DateTime endDate);
        void RegisterAttendance(RegisterAttendanceDto dto);
        void SuggestTheme(SuggestThemeDto dto);
        bool ApproveSuggestedTheme(long assemblyId, long themeId);
        List<AssemblyDto> GetAllForManager(long managerId);
        long Schedule(ScheduleAssemblyDto scheduleAssemblyDto);
    }
}