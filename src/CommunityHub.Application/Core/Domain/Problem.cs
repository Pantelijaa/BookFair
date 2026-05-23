namespace CommunityHub.Application.Core.Domain
{
    public enum PriorityLevel
    {
        Low,
        Medium,
        High
    }

    public enum Status
    {
        Unresolved,
        OptionallyResolved,
        Resolved
    }

    public class Problem
    {
        public long Id { get; private set; }
        public Building Building { get; private set; }
        public string Description { get; private set; }
        public PriorityLevel Priority { get; private set; }
        public Status Status { get; private set; }
        public DateOnly RegisteredAt { get; private set; }

        public Problem(long id, Building building, string description, PriorityLevel priority, Status status, DateOnly registeredAt)
        {
            Id = id;
            Building = building;
            Description = description;
            Priority = priority;
            Status = status;
            RegisteredAt = registeredAt;
        }

        public Problem(Building building, string description, PriorityLevel priority, Status status, DateOnly registeredAt)
        {
            Id = 0;
            Building = building;
            Description = description;
            Priority = priority;
            Status = status;
            RegisteredAt = registeredAt;
        }
    }
}
