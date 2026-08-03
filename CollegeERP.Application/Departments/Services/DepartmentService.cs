using CollegeERP.Application.Common.Models;
using CollegeERP.Application.Common.Interfaces;
using CollegeERP.Application.Departments.DTOs;
using CollegeERP.Application.Departments.Interfaces;
using CollegeERP.Domain.Entities;

namespace CollegeERP.Application.Departments.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DepartmentService(
        IDepartmentRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> CreateAsync(CreateDepartmentDto request)
    {
        if (await _repository.ExistsByNameAsync(request.Name))
        {
            throw new Exception("Department name already exists.");
        }

        if (await _repository.ExistsByCodeAsync(request.Code))
        {
            throw new Exception("Department code already exists.");
        }

        var department = new Department
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim()
        };

        await _repository.AddAsync(department);

        await _unitOfWork.SaveChangesAsync();

        return department.Id;
    }

    public async Task DeleteAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);

        if (department == null || department.IsDeleted)
        {
            throw new Exception("Department not found.");
        }

        department.IsDeleted = true;
        department.IsActive = false;

        _repository.Update(department);

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<List<DepartmentDto>> GetAllAsync()
    {
        var departments = await _repository.GetAllAsync();

        return departments
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Name)
            .Select(x => new DepartmentDto
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code,
                IsActive = x.IsActive
            })
            .ToList();
    }

    public async Task<DepartmentDto?> GetByIdAsync(int id)
    {
        var department = await _repository.GetByIdAsync(id);

        if (department == null || department.IsDeleted)
            return null;

        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            Code = department.Code,
            IsActive = department.IsActive
        };
    }

    public async Task<PagedResult<DepartmentDto>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? sortColumn,
        bool ascending)
    {
        var result = await _repository.GetPagedAsync(
            pageNumber,
            pageSize,
            search,
            sortColumn,
            ascending);

        return new PagedResult<DepartmentDto>
        {
            Items = result.Items.Select(x => new DepartmentDto
            {
                Id = x.Id,
                Name = x.Name,
                Code = x.Code,
                IsActive = x.IsActive
            }).ToList(),

            TotalCount = result.TotalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<List<DepartmentDto>> SearchAsync(string search)
    {
        var departments = await _repository.SearchAsync(search);

        return departments.Select(x => new DepartmentDto
        {
            Id = x.Id,
            Name = x.Name,
            Code = x.Code,
            IsActive = x.IsActive
        }).ToList();
    }

    public async Task UpdateAsync(UpdateDepartmentDto request)
    {
        var department = await _repository.GetByIdAsync(request.Id);

        if (department == null || department.IsDeleted)
        {
            throw new Exception("Department not found.");
        }

        if (department.Name != request.Name &&
            await _repository.ExistsByNameAsync(request.Name))
        {
            throw new Exception("Department name already exists.");
        }

        if (department.Code != request.Code &&
            await _repository.ExistsByCodeAsync(request.Code))
        {
            throw new Exception("Department code already exists.");
        }

        department.Name = request.Name.Trim();
        department.Code = request.Code.Trim();

        _repository.Update(department);

        await _unitOfWork.SaveChangesAsync();
    }
}