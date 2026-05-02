namespace RouteCraft.Application.DTOs;

public class GroupDto
{
    public int GroupID { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsPublic { get; set; } = true;
    public string CreatorId { get; set; } = string.Empty;
    public string? CreatorName { get; set; }
    public int MemberCount { get; set; }
}




