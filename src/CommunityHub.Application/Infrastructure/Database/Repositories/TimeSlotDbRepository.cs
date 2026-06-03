using CommunityHub.Application.API.Dtos;
using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CommunityHub.Application.Infrastructure.Database.Repositories
{
    public class TimeSlotDbRepository : BaseDbRepository, ITimeSlotRepository
    {
        public TimeSlotDbRepository(IDbSession dbSession) : base(dbSession) { }

        public void InsertMany(List<Timeslot> timeSlots) 
        {
            foreach (var slot in timeSlots)
            {
                IDbCommand command = CreateCommand(@"
                    INSERT INTO time_slot (advertisement_id, date, start_time, end_time, is_available)
                    VALUES (@advertisement_id, @date, @start_time, @end_time, @is_available);");

                AddParameter(command, "@advertisement_id", slot.Advertisement.Id);
                AddParameter(command, "@date", slot.Date);
                AddParameter(command, "@start_time", slot.StartTime);
                AddParameter(command, "@end_time", slot.EndTime);
                AddParameter(command, "@is_available", slot.IsAvailable);
                command.ExecuteNonQuery();
            }
        }

        public List<Timeslot> GetAvailableByAdInDateRange(long advertisementId,
                                                          DateOnly rangeStart,
                                                          DateOnly rangeEnd)
        {
            IDbCommand command = CreateCommand(@"
                SELECT ts.id, ts.advertisement_id, ts.date, ts.start_time, ts.end_time
                FROM   time_slot ts
                WHERE  ts.advertisement_id = @adId
                  AND  ts.is_available     = TRUE
                  AND  ts.date BETWEEN @rangeStart AND @rangeEnd
                ORDER  BY ts.date, ts.start_time;");

            AddParameter(command, "@adId", advertisementId);
            AddParameter(command, "@rangeStart", rangeStart);
            AddParameter(command, "@rangeEnd", rangeEnd);

            return ReadList(command, MapRowToTimeslot);
        }

        public void BookTimeslots(List<long> timeslotIds, long bookingAdvertisementId)
        {
            if (timeslotIds.Count == 0) return;

            IDbCommand command = CreateCommand(string.Empty);
            var paramNames = new StringBuilder();

            for (int i = 0; i < timeslotIds.Count; i++)
            {
                string paramName = $"@id{i}";
                if (i > 0) paramNames.Append(", ");
                paramNames.Append(paramName);
                AddParameter(command, paramName, timeslotIds[i]);
            }

            AddParameter(command, "@bookingAdId", bookingAdvertisementId);
            command.CommandText = $@"
                UPDATE time_slot
                SET    is_available             = FALSE,
                       booking_advertisement_id = @bookingAdId
                WHERE  id IN ({paramNames})
                  AND  is_available = TRUE;";

            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Spec 2.4: "Za svaki oglas može videti listu zauzetih termina
        ///            i koji oglasi su vezani za te termine."
        /// Vraća termine koji PRIPADAJU oglasu advertisementId, zajedno
        /// s opisom oglasa koji ih je rezervisao i imenom tog stanara.
        /// </summary>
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
                JOIN   advertisement ba ON ba.id = ts.booking_advertisement_id
                JOIN   users         u  ON u.id  = ba.resident_id
                WHERE  ts.advertisement_id          = @myAdId
                  AND  ts.is_available              = FALSE
                  AND  ts.booking_advertisement_id IS NOT NULL
                ORDER  BY ts.date, ts.start_time;");

            AddParameter(command, "@myAdId", advertisementId);
            return ReadList(command, MapRowToBookedTimeslotDto);
        }

        
        public List<long> GetAdvertisementIdsByTimeslotIds(List<long> timeslotIds)
        {
            if (timeslotIds.Count == 0) return new List<long>();

            IDbCommand command = CreateCommand(string.Empty); 
            var paramNames = new StringBuilder();
            for (int i = 0; i < timeslotIds.Count; i++)
            {
                string p = $"@id{i}";
                if (i > 0) paramNames.Append(", ");//pravi list parametara @id0, @id1, ... za SQL IN
                paramNames.Append(p);
                AddParameter(command, p, timeslotIds[i]);
            }

            //DISTINCT jer možda dobijemo duplikate ako se više timeslotova odnosi na isti oglas
            command.CommandText = $@"
                SELECT DISTINCT advertisement_id 
                FROM   time_slot
                WHERE  id IN ({paramNames});";

            var ids = new List<long>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
                ids.Add(Convert.ToInt64(reader["advertisement_id"]));
            return ids;
        }

        // Privatni mapperi 

        private static Timeslot MapRowToTimeslot(IDataReader reader)
        {
            // Shell Advertisement, samo Id je relevantan ovdje
            var adShell = new Advertisement(
                id: Convert.ToInt64(reader["advertisement_id"]),
                resident: null!,
                building: null!,
                description: string.Empty,
                startDate: DateOnly.MinValue,
                endDate: DateOnly.MinValue,
                category: AdvertisementCategory.Other,
                type: AdvertisementType.Offering,
                status: AdvertisementStatus.Active,
                timeSlots: new List<Timeslot>()
            );

            object dateRaw = reader["date"];
            DateOnly date = dateRaw is DateOnly d ? d : DateOnly.FromDateTime(Convert.ToDateTime(dateRaw));

            return new Timeslot(
                id: Convert.ToInt64(reader["id"]),
                advertisement: adShell,
                date: date,
                startTime: reader["start_time"] is TimeOnly t1 ? t1 : TimeOnly.FromTimeSpan((TimeSpan)reader["start_time"]),
                endTime: reader["end_time"] is TimeOnly t2 ? t2 : TimeOnly.FromTimeSpan((TimeSpan)reader["end_time"]),
                isAvailable: true
            );
        }

        private static BookedTimeslotDto MapRowToBookedTimeslotDto(IDataReader reader)
        {
            object dateRaw = reader["date"];
            DateOnly date = dateRaw is DateOnly d ? d : DateOnly.FromDateTime(Convert.ToDateTime(dateRaw));

            return new BookedTimeslotDto()
            {
                Id = Convert.ToInt64(reader["id"]),
                Date = date.ToString("dd.MM.yyyy."),
                StartTime = (reader["start_time"] is TimeOnly t1 ? t1 : TimeOnly.FromTimeSpan((TimeSpan)reader["start_time"])).ToString("HH:mm"),
                EndTime = (reader["end_time"] is TimeOnly t2 ? t2 : TimeOnly.FromTimeSpan((TimeSpan)reader["end_time"])).ToString("HH:mm"),
                BookingAdDescription = reader["booking_ad_description"].ToString()!,
                BookingResidentFullName =
                    $"{reader["booking_resident_name"]} {reader["booking_resident_surname"]}"
            };
        }
    }
}