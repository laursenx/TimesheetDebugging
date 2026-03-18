namespace TimesheetApproval.Domain.Entities;

public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsBillable { get; set; }
}
