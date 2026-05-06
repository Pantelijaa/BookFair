using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Connections;
using System.Data;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class BuildingDbRepository : BaseDbRepository, IBuildingRepository
    {
        private readonly IAddressRepository _addressRepo;
        private readonly IFloorRepository _floorRepo;
        private readonly IApartmentRepository _apartmentRepo;
        private readonly IBuildingImageRepository _buildingImageRepo;

        public BuildingDbRepository(
            IDbSession dbSession,
            IAddressRepository addressRepo,
            IFloorRepository floorRepo,
            IApartmentRepository apartmentRepo,
            IBuildingImageRepository buildingImageRepo) : base(dbSession)
        {
            _addressRepo = addressRepo;
            _floorRepo = floorRepo;
            _apartmentRepo = apartmentRepo;
            _buildingImageRepo = buildingImageRepo;
        }

           
        public List<Building> GetAll(string? addressFilter, string? neighborhoodFilter,
            string? cityFilter, string? countryFilter)
        {
            IDbCommand command = CreateCommand(@"
                SELECT
                    b.id,
                    b.number_of_floors,
                    a.id,    a.street,  a.number,
                    n.id,    n.name,
                    c.id,    c.name,
                    cntry.id, cntry.name, cntry.label,
                    (SELECT COUNT(*) 
                    FROM floor f 
                    JOIN apartment ap ON ap.floor_id = f.id 
                    WHERE f.building_id = b.id) AS total_apartments,
                    (SELECT STRING_AGG(bi.url, '|'  ORDER BY bi.id)
                    FROM building_image bi
                    WHERE bi.building_id = b.id)  AS  image_paths
                FROM building b
                JOIN address      a     ON b.address_id      = a.id
                JOIN neighborhood n     ON b.neighborhood_id = n.id
                JOIN city         c     ON n.city_id         = c.id
                JOIN country      cntry ON c.country_id      = cntry.id
                WHERE
                    (@address      = '' OR a.street    ILIKE '%' || @address      || '%')
                AND (@neighborhood = '' OR n.name      ILIKE '%' || @neighborhood || '%')
                AND (@city         = '' OR c.name      ILIKE '%' || @city         || '%')
                AND (@country      = '' OR cntry.name  ILIKE '%' || @country      || '%')
                ORDER BY a.street, a.number");

            
            AddParameter(command, "@address", addressFilter ?? string.Empty);
            AddParameter(command, "@neighborhood", neighborhoodFilter ?? string.Empty);
            AddParameter(command, "@city", cityFilter ?? string.Empty);
            AddParameter(command, "@country", countryFilter ?? string.Empty);

            return ReadList(command, MapReaderToBuilding);
        }

        public Building? GetById(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT
                    b.id,
                    b.number_of_floors,
                    a.id, a.street, a.number,
                    n.id, n.name,
                    c.id, c.name,
                    cntry.id, cntry.name, cntry.label,
                    (SELECT COUNT(*) 
                    FROM floor f 
                    JOIN apartment ap ON ap.floor_id = f.id 
                    WHERE f.building_id = b.id) AS total_apartments,
                    (SELECT STRING_AGG(bi.url, '|'  ORDER BY bi.id)
                    FROM building_image bi
                    WHERE bi.building_id = b.id)  AS  image_paths
                FROM building b
                JOIN address      a     ON b.address_id      = a.id
                JOIN neighborhood n     ON b.neighborhood_id = n.id
                JOIN city         c     ON n.city_id         = c.id
                JOIN country      cntry ON c.country_id      = cntry.id
                WHERE b.id = @buildingId");

            AddParameter(command, "@buildingId", buildingId);

            return ReadSingle(command, MapReaderToBuilding);
        }

        public List<Building> GetAllByManagerId(long managerId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT
                    b.id,
                    b.number_of_floors,
                    a.id, a.street, a.number,
                    n.id, n.name,
                    c.id, c.name,
                    cntry.id, cntry.name, cntry.label,
                    (SELECT COUNT(*) 
                    FROM floor f 
                    JOIN apartment ap ON ap.floor_id = f.id 
                    WHERE f.building_id = b.id) AS total_apartments,
                    (SELECT STRING_AGG(bi.url, '|'  ORDER BY bi.id)
                    FROM building_image bi
                    WHERE bi.building_id = b.id)  AS  image_paths
                FROM building b
                JOIN address      a     ON b.address_id      = a.id
                JOIN neighborhood n     ON b.neighborhood_id = n.id
                JOIN city         c     ON n.city_id         = c.id
                JOIN country      cntry ON c.country_id      = cntry.id
                WHERE b.manager_id = @managerId
                ORDER BY a.street, a.number");
            AddParameter(command, "@managerId", managerId);
            return ReadList(command, MapReaderToBuilding);
        }

        public long Insert(Building building, long managerId)
        {
            // First insert Address to get its ID
            building.Address.Id = _addressRepo.Insert(building.Address);

            IDbCommand command = CreateCommand(@"
                INSERT INTO building (manager_id, address_id, neighborhood_id, city_id, number_of_floors)
                VALUES (@managerId, @addressId, @neighborhoodId, @cityId, @numberOfFloors)
                RETURNING id;");

            AddParameter(command, "@managerId", managerId);
            AddParameter(command, "@addressId", building.Address.Id);
            AddParameter(command, "@neighborhoodId", building.Neighborhood.Id);
            AddParameter(command, "@cityId", building.City.Id);
            AddParameter(command, "@numberOfFloors", building.NumberOfFloors);

            long buildingId = Convert.ToInt64(command.ExecuteScalar());

            InsertFloorsAndApartments(building.Floors, buildingId);
            InsertImages(building.Images, buildingId);
            return buildingId;
        }

         private void InsertFloorsAndApartments(List<Floor> floors, long buildingId)
        {
            foreach (Floor floor in floors)
            {
                long floorId = _floorRepo.Insert(floor, buildingId);
                foreach (Apartment apt in floor.Apartments)
                    _apartmentRepo.Insert(apt, floorId);
            }
        }
 
        private void InsertImages(List<BuildingImage> images, long buildingId)
        {
            foreach (BuildingImage img in images)
                _buildingImageRepo.Insert(img, buildingId);
        }

        private Building MapReaderToBuilding(IDataReader reader)
        {
            long id = reader.GetInt64(0);
            int numberOfFloors = reader.GetInt32(1);

            long addressId = reader.GetInt64(2);
            string street = reader.GetString(3);
            int streetNumber = reader.GetInt32(4);

            long neighborhoodId = reader.GetInt64(5);
            string neighborhoodName = reader.GetString(6);

            long cityId = reader.GetInt64(7);
            string cityName = reader.GetString(8);

            long countryId = reader.GetInt64(9);
            string countryName = reader.GetString(10);
            string countryLabel = reader.GetString(11);
            int totalApartments = reader.GetInt32(12);

            List<BuildingImage> images = new List<BuildingImage>();
            if (!reader.IsDBNull(13))
            {
                string rawImages = reader.GetString(13);
                images = rawImages.Split('|')
                                  .Select(url => new BuildingImage(url))
                                  .ToList();
            }

            Country country = new(countryId, countryName, countryLabel);
            City city = new(cityId, cityName, country);
            Neighborhood neighborhood = new(neighborhoodId, neighborhoodName, city);
            Address address = new(addressId, street, streetNumber);

            return new Building(
                id, address, neighborhood, city,
                numberOfFloors, images, totalApartments);
        }
    }
}