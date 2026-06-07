using System;
using System.Collections.Generic;
using System.Text;

namespace CommunityHub.Application.Core.Domain
{
    public class ServicerReview
    {
        public int Id { get; set; }
        public ServiceAppointment ServiceAppointment { get; set; }
        public string Comment { get; set; }
        public int QualityRating { get; set; }
        public int CommunicationRating { get; set; }
        public DateTime CreatedAt { get; set; }

        public ServicerReview(int id, ServiceAppointment serviceAppointment, string comment, int qualityRating, int communicationRating, DateTime createdAt)
        {
            Id = id;
            ServiceAppointment = serviceAppointment;
            Comment = comment;
            QualityRating = qualityRating;
            CommunicationRating = communicationRating;
            CreatedAt = createdAt;
        }
        public bool isValid(DateOnly scheduledDate)
        {
            return isRatingValid() && DateOnly.FromDateTime(CreatedAt) <= scheduledDate.AddDays(10);
        }
        public bool isEditable(DateTime recreatedAt)
        {
            return isRatingValid() && recreatedAt <= CreatedAt.AddDays(3);
        }
        private bool isRatingValid()
        {
            return QualityRating >= 1 && QualityRating <= 5 && CommunicationRating >= 1 && CommunicationRating <= 5;
        }
    }
}
