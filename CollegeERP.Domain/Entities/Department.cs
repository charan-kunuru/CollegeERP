using CollegeERP.Domain.Common;

namespace CollegeERP.Domain.Entities;

public class Department : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;
}