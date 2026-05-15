namespace CommunityHub.Application.API.Dtos
{
    public class BuildingAccessRequestQuery
    {
        public string? StatusFilter { get; set; }
        public bool SortAscending { get; set; } = false;
    }
}
