namespace RouteCraft.Application.DTOs;

public class CreateGroupCommentDto
{
    public string Text { get; set; } = string.Empty;
    public string AuthorID { get; set; } = string.Empty;
    public int GroupID { get; set; }
}




