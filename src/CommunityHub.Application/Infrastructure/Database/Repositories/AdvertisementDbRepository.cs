using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Core.ReadModels;
using CommunityHub.Application.Infrastructure.Session;
using System.Data;


namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class AdvertisementDbRepository : BaseDbRepository, IAdvertisementRepository
    {
        public AdvertisementDbRepository(IDbSession dbSession) : base(dbSession){}

        public long Insert(Advertisement advertisement)
        {
            IDbCommand command = CreateCommand(@" 
                INSERT INTO advertisement (resident_id, building_id, description, start_date, end_date, category, type, status)
                VALUES (@resident_id, @building_id, @description, @start_date, @end_date, @category, @type, @status)
                RETURNING id;");

            AddParameter(command, "@resident_id", advertisement.Resident.Id);
            AddParameter(command, "@building_id", advertisement.Building.Id);
            AddParameter(command, "@description", advertisement.Description);
            AddParameter(command, "@start_date", advertisement.StartDate);
            AddParameter(command, "@end_date", advertisement.EndDate);
            AddParameter(command, "@category", advertisement.Category.ToString());
            AddParameter(command, "@type", advertisement.Type.ToString());
            AddParameter(command, "@status", advertisement.Status.ToString());

            object? result = command.ExecuteScalar();
            if(result != null)
            {
                return Convert.ToInt64(result);
                
            }
            throw new Exception("Failed to insert ad");

        }
        public Advertisement? GetById(long id)
        {
            IDbCommand command = CreateCommand(@"
                SELECT a.id, a.resident_id, a.building_id, a.description,
                       a.start_date, a.end_date, a.category, a.type, a.status,
                       u.name AS resident_name, u.surname AS resident_surname
                FROM advertisement a
                JOIN ""user"" u ON u.id = a.resident_id
                WHERE a.id = @id;");

            AddParameter(command, "@id", id);
            return ReadSingle(command, MapReaderToAdvertisement);   //****
        }
        public List<Advertisement> GetActiveByBuildingId(long buildingId)       //****
        {
            IDbCommand command = CreateCommand(@"
                SELECT a.id, a.resident_id, a.building_id, a.description,
                       a.start_date, a.end_date, a.category, a.type, a.status,
                       u.name AS resident_name, u.surname AS resident_surname
                FROM advertisement a
                JOIN users u ON u.id = a.resident_id
                WHERE a.building_id = @building_id
                  AND a.status = 'Active'
                ORDER BY a.start_date;");


            AddParameter(command, "@building_id", buildingId);
        
            return ReadList(command, MapReaderToAdvertisement);
        }

        public List<Advertisement> GetArchivedByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT a.id, a.resident_id, a.building_id, a.description,
                       a.start_date, a.end_date, a.category, a.type, a.status,
                       u.name AS resident_name, u.surname AS resident_surname
                FROM advertisement a
                JOIN users u ON u.id = a.resident_id
                WHERE a.building_id = @building_id
                  AND a.status = 'Archived'
                ORDER BY a.start_date;");
            AddParameter(command, "@building_id", buildingId);
            return ReadList(command, MapReaderToAdvertisement);
        }

        public void ArchiveExpiredAds()
        {
            IDbCommand command = CreateCommand(@"
                UPDATE advertisement
                SET status = 'Archived'
                WHERE status = 'Active'
                  AND end_date < @today;");

            AddParameter(command, "@today", DateOnly.FromDateTime(DateTime.Today));
            command.ExecuteNonQuery();
        }

        public List<Advertisement> GetMatchingAds(AdvertisementCategory category, AdvertisementType oppositeType, DateOnly startDate, DateOnly endDate, long buildingId, long excludeId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT a.id, a.resident_id, a.building_id, a.description,
                       a.start_date, a.end_date, a.category, a.type, a.status,
                       u.name AS resident_name, u.surname AS resident_surname
                FROM advertisement a
                JOIN ""user"" u ON u.id = a.resident_id
                WHERE a.building_id = @building_id AND a.status = 'Active'
                  AND a.category = @category AND a.type = @opposite_type
                  AND a.start_date <= @end_date AND a.end_date >= @start_date
                  AND a.id != @exclude_id;");

            AddMatchingAdsParameters(command, category, oppositeType, startDate, endDate, buildingId, excludeId);
            return ReadList(command, MapReaderToAdvertisement);
        }

        /* BITNO: QUERY NE RADI KAKO TREBA */
        public MostActiveResidentReadModel GetMostActiveResidentByBuildingId(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT u.id, u.name, u.surname, COUNT(ts.id) AS activity_count
                FROM users u
                JOIN advertisement a ON a.resident_id = u.id
                JOIN time_slot ts ON ts.advertisement_id = a.id
                WHERE a.building_id = @building_id AND a.type = 'Offering'
                GROUP BY u.id, u.name, u.surname
                ORDER BY activity_count DESC
                LIMIT 1;");
            AddParameter(command, "@building_id", buildingId);

            return ReadSingle(command, MapMostActiveResidentFromReader) ?? new MostActiveResidentReadModel(0, "", "", 0);
        }

        public int GetActiveCountForCategory(long buildingId, string category)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(id) AS ad_count
                FROM advertisement
                WHERE building_id = @building_id AND status = 'Active' AND category = @category::advertisement_category;");
            AddParameter(command, "@building_id", buildingId);
            AddParameter(command, "@category", category);

            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt32(result);
            }
            return 0;
        }

        public DateOnly? GetOldestStartDateInBuilding(long buildingId)
        {
            IDbCommand command = CreateCommand(@"
                SELECT MIN(start_date) AS oldest_date
                FROM advertisement
                WHERE building_id = @building_id;");
            AddParameter(command, "@building_id", buildingId);
            object? result = ReadSingle(command, reader => reader["oldest_date"]);
            if (result != null && result != DBNull.Value)
            {
                return DateOnly.Parse(result.ToString()!);
            }
            return null;
        }

        public int GetCountByTypeInRange(long buildingId, DateOnly startDate, DateOnly endDate, AdvertisementType type)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(id) AS ad_count
                FROM advertisement
                WHERE building_id = @building_id AND type = @type::advertisement_type
                  AND start_date <= @end_date::date AND end_date >= @start_date::date;");
            AddParameter(command, "@building_id", buildingId);
            AddParameter(command, "@type", type.ToString());
            AddParameter(command, "@start_date", startDate.ToString("yyyy-MM-dd"));
            AddParameter(command, "@end_date", endDate.ToString("yyyy-MM-dd"));
            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt32(result);
            }
            return 0;
        }

        public int GetCountByTypeAndCategoryInRange(long buildingId, DateOnly startDate, DateOnly endDate, AdvertisementType type, AdvertisementCategory category)
        {
            IDbCommand command = CreateCommand(@"
                SELECT COUNT(id) AS ad_count
                FROM advertisement
                WHERE building_id = @building_id AND type = @type::advertisement_type
                  AND category = @category::advertisement_category
                  AND start_date <= @end_date::date AND end_date >= @start_date::date;");
            AddParameter(command, "@building_id", buildingId);
            AddParameter(command, "@type", type.ToString());
            AddParameter(command, "@category", category.ToString());
            AddParameter(command, "@start_date", startDate.ToString("yyyy-MM-dd"));
            AddParameter(command, "@end_date", endDate.ToString("yyyy-MM-dd"));
            object? result = command.ExecuteScalar();
            if (result != null)
            {
                return Convert.ToInt32(result);
            }
            return 0;
        }

        private void AddMatchingAdsParameters(IDbCommand cmd, AdvertisementCategory category,
            AdvertisementType oppositeType, DateOnly startDate, DateOnly endDate, long buildingId, long excludeId)
        {
            AddParameter(cmd, "@building_id", buildingId);
            AddParameter(cmd, "@category", category.ToString());
            AddParameter(cmd, "@opposite_type", oppositeType.ToString());
            AddParameter(cmd, "@start_date", startDate);
            AddParameter(cmd, "@end_date", endDate);
            AddParameter(cmd, "@exclude_id", excludeId);
        }

        public void UpdateStatus(long Id, AdvertisementStatus status)
        {
            IDbCommand command = CreateCommand(@"
                UPDATE advertisement SET status = @status WHERE id = @id;");

            AddParameter(command, "@status", status.ToString());
            AddParameter(command, "@id", Id);
            command.ExecuteNonQuery();
        }

        private void InitializeAvailableCategories(Dictionary<AdvertisementCategory, int> dict)
        {
            foreach (AdvertisementCategory category in Enum.GetValues(typeof(AdvertisementCategory)))
            {
                dict[category] = 0;
            }
        }

        private void PopulateAvailableCategories(Dictionary<AdvertisementCategory, int> dict, List<Tuple<AdvertisementCategory, int>> dbResult)
        {
            foreach (var result in dbResult)
            {
                dict[result.Item1] = result.Item2;
            }
        }

        private Advertisement MapReaderToAdvertisement(IDataReader reader) =>
            new(
                id: Convert.ToInt64(reader["id"]),
                resident: MapCreatorFromReader(reader),
                building: MapBuildingShellFromReader(reader),
                description: reader["description"].ToString()!,
                startDate: DateOnly.Parse(reader["start_date"].ToString()!),
                endDate: DateOnly.Parse(reader["end_date"].ToString()!),
                category: Enum.Parse<AdvertisementCategory>(reader["category"].ToString()!),
                type: Enum.Parse<AdvertisementType>(reader["type"].ToString()!),
                status: Enum.Parse<AdvertisementStatus>(reader["status"].ToString()!),
                timeSlots: new List<Timeslot>()
            );

        private MostActiveResidentReadModel MapMostActiveResidentFromReader(IDataReader reader) =>
            new(
                id: Convert.ToInt64(reader["id"]),
                firstName: reader["name"].ToString()!,
                lastName: reader["surname"].ToString()!,
                activityCount: Convert.ToInt32(reader["activity_count"])
            );

        private User MapCreatorFromReader(IDataReader reader) =>
            new(
                id: Convert.ToInt64(reader["resident_id"]),
                name: reader["resident_name"].ToString()!,
                surname: reader["resident_surname"].ToString()!
            );

        private Building MapBuildingShellFromReader(IDataReader reader) =>
            new(
                id: Convert.ToInt64(reader["building_id"]),
                manager: null!,
                address: null!,
                neighborhood: null!,
                city: null!,
                numberOfFloors: 0,
                floors: new List<Floor>(),
                pathToImages: new List<BuildingImage>()
            );

        public List<BookedTimeslotDto> GetBookedTimeslotsForAd(long advertisementId)
        {
            IDbCommand command = CreateCommand(@"
        SELECT ts.id,
               ts.date,
               ts.start_time,
               ts.end_time,
               ba.description AS booking_ad_description,
               u.name         AS booking_resident_name,
               u.surname      AS booking_resident_surname
        FROM   time_slot ts
        JOIN   advertisement ba ON ba.id  = ts.booking_advertisement_id
        JOIN   users         u  ON u.id   = ba.resident_id
        WHERE  ts.advertisement_id        = @myAdId
          AND  ts.is_available            = FALSE
          AND  ts.booking_advertisement_id IS NOT NULL
        ORDER  BY ts.date, ts.start_time;");

            AddParameter(command, "@myAdId", advertisementId);

            return ReadList(command, MapRowToBookedTimeslotDto); 
        }
        private static BookedTimeslotDto MapRowToBookedTimeslotDto(IDataReader reader) =>
    new()
    {
        Id = Convert.ToInt64(reader["id"]),
        
        Date = DateOnly.FromDateTime(Convert.ToDateTime(reader["date"])).ToString("dd.MM.yyyy."),
        StartTime = TimeOnly.FromTimeSpan((TimeSpan)reader["start_time"]).ToString("HH:mm"),
        EndTime = TimeOnly.FromTimeSpan((TimeSpan)reader["end_time"]).ToString("HH:mm"),
        BookingAdDescription = reader["booking_ad_description"].ToString()!,
        BookingResidentFullName = $"{reader["booking_resident_name"]} {reader["booking_resident_surname"]}"
    };
    }
}
