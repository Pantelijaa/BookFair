using Npgsql.TypeMapping;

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
        public User Reporter { get; private set; }
        public Building Building { get; private set; }
        public string Description { get; private set; }
        public PriorityLevel Priority { get; private set; }
        public Status Status { get; private set; }
        public DateOnly CreatedAt { get; private set; }

        public Problem(long id, User reporter, Building building, string description, PriorityLevel priority, Status status, DateOnly createdAt)
        {
            Id = id;
            Reporter = reporter;
            Building = building;
            Description = description;
            Priority = priority;
            Status = status;
            CreatedAt = createdAt;
        }

        public Problem(User reporter, Building building, string description, PriorityLevel priority, Status status, DateOnly createdAt)
        {
            Id = 0;
            Reporter = reporter;
            Building = building;
            Description = description;
            Priority = priority;
            Status = status;
            CreatedAt = createdAt;
        }

        public void OptionallyResolve()
        {
            if (Status == Status.Unresolved)
            {
                Status = Status.OptionallyResolved;
            }
            else
            {
                throw new InvalidOperationException("Only unresolved problems can be marked as optionally resolved.");
            }
        }

        // Spec 2.7: "Stanar koji je prijavio problem mora potvrditi da je rešen,
        // pa tek onda prijava problema dobija status 'rešen'."
        public void ConfirmResolution()
        {
            if (Status != Status.OptionallyResolved)
                throw new InvalidOperationException("Problem mora biti 'potencijalno rešen' da bi stanar mogao da potvrdi.");

            Status = Status.Resolved;
        }
    }
}
