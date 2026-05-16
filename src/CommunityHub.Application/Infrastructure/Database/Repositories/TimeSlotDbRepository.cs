using CommunityHub.Application.Core.Domain;
using CommunityHub.Application.Core.Domain.RepositoryInterfaces;
using CommunityHub.Application.Infrastructure.Session;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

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
              AND  ts.is_available = TRUE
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

        //Privatni mapper Mapira red iz ReadList-a na Timeslot  
        private static Timeslot MapRowToTimeslot(IDataReader reader)
        {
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

            return new Timeslot(
                id: Convert.ToInt64(reader["id"]),
                advertisement: adShell,
                date: DateOnly.FromDateTime(Convert.ToDateTime(reader["date"])),
                startTime: TimeOnly.FromTimeSpan((TimeSpan)reader["start_time"]),
                endTime: TimeOnly.FromTimeSpan((TimeSpan)reader["end_time"]),
                isAvailable: true
            );
        }
    }
}
