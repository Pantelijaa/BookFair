using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain.RepositoryInterfaces
{
    public interface ITimeSlotRepository
    {
        void InsertMany(List<Timeslot> timeSlots); //bulk insert svih termina za oglas odjednom
    }
}
