using CommunityHub.Application.Database.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Database.UnitOfWork
{
    public class BuildingUnitOfWork : BaseUnitOfWork
    {
        private UserDbRepository? _userDbRepository;
        private AddressDbRepository? _addressDbRepository;
        private NeighborhoodDbRepository? _neighborhoodDbRepository;
        private FloorDbRepository? _floorDbRepository;
        private ApartmentDbRepository? _apartmentDbRepository;
        private BuildingImageDbRepository? _buildingImageDbRepository;

        public UserDbRepository UserDbRepository => _userDbRepository ??= new UserDbRepository();
        public AddressDbRepository AddressDbRepository => _addressDbRepository ??= new AddressDbRepository();
        public NeighborhoodDbRepository NeighborhoodDbRepository => _neighborhoodDbRepository ??= new NeighborhoodDbRepository();
        public FloorDbRepository FloorDbRepository => _floorDbRepository ??= new FloorDbRepository();
        public ApartmentDbRepository ApartmentDbRepository => _apartmentDbRepository ??= new ApartmentDbRepository();
        public BuildingImageDbRepository BuildingImageDbRepository => _buildingImageDbRepository ??= new BuildingImageDbRepository();
    }
}
