namespace Demo_DAL.Models;

public class Permission
{
    public int Id { get; set; }
    public string PermissionKey { get; set; } = null!;
    public string? Description { get; set; }
}
