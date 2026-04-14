using System;
using System.Collections.Generic;
using CommunityHub.Application.Core.Domain;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface IBuildingImageRepository
    {
        void Insert(BuildingImage img, long buildingId);
    }
}
