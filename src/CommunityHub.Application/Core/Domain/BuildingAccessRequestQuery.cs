namespace CommunityHub.Application.Core.Domain
{
    public class BuildingAccessRequestQuery
    {
        public string? StatusFilter { get; set; }
        public bool SortAscending { get; set; } = false;
    }
}
