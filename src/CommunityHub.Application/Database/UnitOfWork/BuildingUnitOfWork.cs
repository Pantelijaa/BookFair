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
        private BuildingDbRepository? _buildingDbRepository;

        public UserDbRepository UserDbRepository => _userDbRepository ??= new UserDbRepository(this);
        public AddressDbRepository AddressDbRepository => _addressDbRepository ??= new AddressDbRepository(this);
        public NeighborhoodDbRepository NeighborhoodDbRepository => _neighborhoodDbRepository ??= new NeighborhoodDbRepository(this);
        public FloorDbRepository FloorDbRepository => _floorDbRepository ??= new FloorDbRepository(this);
        public ApartmentDbRepository ApartmentDbRepository => _apartmentDbRepository ??= new ApartmentDbRepository(this);
        public BuildingImageDbRepository BuildingImageDbRepository => _buildingImageDbRepository ??= new BuildingImageDbRepository(this);
        public BuildingDbRepository BuildingDbRepository => _buildingDbRepository ??= new BuildingDbRepository(this);
    }
}
