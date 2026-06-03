public class CityObjectDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public long DistrictId { get; set; }
    public int VoteCount { get; set; }
    public DateOnly? LastVisitDate { get; set; } // Promeni DateTime? u DateOnly?
}