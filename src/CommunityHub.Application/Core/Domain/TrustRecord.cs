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

        // Threshold table: (minEvents, level) — ordered ascending
        private static readonly (int MinEvents, CitizenLevel Level)[] LevelThresholds =
        {
            (0,  CitizenLevel.InactiveCitizen),
            (5,  CitizenLevel.ActiveCitizen),
            (11, CitizenLevel.DistinguishedCitizen),
            (16, CitizenLevel.TrustedCitizen),
        };

        public TrustRecord(long citizenId, long districtId, long organizedEventsCount,
            long volunteeredEventsCount, DateTime memberSince)
        {
            CitizenId = citizenId;
            DistrictId = districtId;
            OrganizedEventsCount = organizedEventsCount;
            VolunteeredEventsCount = volunteeredEventsCount;
            MemberSince = memberSince;
        }

        public CitizenLevel ComputeLevel()
        {
            if (IsNewMember()) return CitizenLevel.NewInDistrict;

            int total = (int)(OrganizedEventsCount + VolunteeredEventsCount);
            return LevelThresholds.Last(t => total >= t.MinEvents).Level;
        }

        private bool IsNewMember() =>
            (DateTime.Now - MemberSince).TotalDays < 365;
    }
}
