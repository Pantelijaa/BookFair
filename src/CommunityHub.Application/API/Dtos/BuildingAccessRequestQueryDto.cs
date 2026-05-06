namespace CommunityHub.Application.API.Dtos
{
    public class BuildingAccessRequestQueryDto
    {
        public string? StatusFilter { get; set; }
        public bool SortAscending { get; set; } = false;
    }
}
