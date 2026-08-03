using CollegeERP.Application.Common.Interfaces;
using CollegeERP.Domain.Entities;

namespace CollegeERP.Application.Departments.Interfaces;

public interface IDepartmentRepository : IGenericRepository<Department>
{
    Task<bool> ExistsByNameAsync(string name);

    Task<bool> ExistsByCodeAsync(string code);

    Task<Department?> GetByCodeAsync(string code);

    Task<List<Department>> SearchAsync(string search);

    Task<(List<Department> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? sortColumn,
        bool ascending);
}