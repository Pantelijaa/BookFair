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

    }
}
