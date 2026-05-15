namespace CommunityHub.Application.Core.Domain
{
    public enum CitizenLevel
    {
        NewInDistrict,
        InactiveCitizen,
        ActiveCitizen,
        DistinguishedCitizen,
        TrustedCitizen
    }
    public class TrustRecord
    {
        public long CitizenId { get; private set; }
        public long DistrictId { get; private set; }
        public long OrganizedEventsCount { get; private set; }
        public long VolunteeredEventsCount { get; private set; }
        public DateTime MemberSince { get; private set; }

        public TrustRecord(long citizenId, long districtId, long organizedEventsCount, long volunteeredEventsCount, DateTime memberSince)
        {
            CitizenId = citizenId;
            DistrictId = districtId;
            OrganizedEventsCount = organizedEventsCount;
            VolunteeredEventsCount = volunteeredEventsCount;
            MemberSince = memberSince;
        }

        public CitizenLevel ComputeLevel()
        {
            bool isNewMember = (DateTime.Now - MemberSince).TotalDays < 365;
            if(isNewMember)
            {
                return CitizenLevel.NewInDistrict;
            }
            int totalEvents = (int)(OrganizedEventsCount + VolunteeredEventsCount);

            if (totalEvents < 5) return CitizenLevel.InactiveCitizen;
            if(totalEvents <= 10) return CitizenLevel.ActiveCitizen;
            if (totalEvents <= 15) return CitizenLevel.DistinguishedCitizen;
            return CitizenLevel.TrustedCitizen;
        }

    }
}
