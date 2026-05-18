using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.API.Dtos
{
    public class SharedRoomBookingRequestDTO
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }

        public long RoomId { get; set; }
        public string RoomType { get; set; }

        public string RequesterName { get; set; }
        public string RequesterSurname { get; set; }

        public string StartDate { get; set; }
        public string EndDate { get; set; }

    }
}
