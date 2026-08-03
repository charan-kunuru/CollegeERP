using CollegeERP.Application.Common.Interfaces;
using CollegeERP.Application.Departments.Interfaces;
using CollegeERP.Domain.Entities;
using CollegeERP.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollegeERP.Infrastructure.Persistence.Repositories;

public class DepartmentRepository
    : GenericRepository<Department>, IDepartmentRepository
{
    public DepartmentRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _dbSet.AnyAsync(x =>
            x.Name == name &&
            !x.IsDeleted);
    }

    public async Task<bool> ExistsByCodeAsync(string code)
    {
        return await _dbSet.AnyAsync(x =>
            x.Code == code &&
            !x.IsDeleted);
    }

    public async Task<Department?> GetByCodeAsync(string code)
    {
        return await _dbSet
            .FirstOrDefaultAsync(x =>
                x.Code == code &&
                !x.IsDeleted);
    }

    public async Task<List<Department>> SearchAsync(string search)
    {
        search = search.Trim();

        return await _dbSet
            .Where(x =>
                !x.IsDeleted &&
                (x.Name.Contains(search) ||
                 x.Code.Contains(search)))
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public async Task<(List<Department> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? sortColumn,
        bool ascending)
    {
        IQueryable<Department> query = _dbSet
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x =>
                x.Name.Contains(search) ||
                x.Code.Contains(search));
        }

        query = (sortColumn?.ToLower()) switch
        {
            "code" => ascending
                ? query.OrderBy(x => x.Code)
                : query.OrderByDescending(x => x.Code),

            _ => ascending
                ? query.OrderBy(x => x.Name)
                : query.OrderByDescending(x => x.Name)
        };

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}