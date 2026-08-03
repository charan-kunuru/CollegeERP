using CollegeERP.Application.Departments.DTOs;
using CollegeERP.Application.Common.Models;
namespace CollegeERP.Application.Departments.Interfaces;

public interface IDepartmentService
{
    Task<List<DepartmentDto>> GetAllAsync();

    Task<DepartmentDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateDepartmentDto request);

    Task UpdateAsync(UpdateDepartmentDto request);

    Task DeleteAsync(int id);

    Task<List<DepartmentDto>> SearchAsync(string search);

    Task<PagedResult<DepartmentDto>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? sortColumn,
        bool ascending);
}