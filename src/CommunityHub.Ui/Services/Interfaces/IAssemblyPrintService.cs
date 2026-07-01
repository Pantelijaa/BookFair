using CommunityHub.Application.API.Dtos;
using System;
using System.Collections.Generic;

namespace CommunityHub.Ui.Services.Interfaces
{
    public interface IAssemblyPrintService
    {
        void GenerateAndPreview(long buildingId, DateTime dateFrom, DateTime dateTo);
    }
}
