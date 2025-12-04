namespace RouteCraft.Application.DTOs;

public class GroupDto
{
    public int GroupID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int ActivityTypeID { get; set; }
    public string? ActivityTypeName { get; set; }
    public int MemberCount { get; set; }
}




