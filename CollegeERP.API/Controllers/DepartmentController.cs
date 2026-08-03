using CollegeERP.Application.Common.Models;
using CollegeERP.Application.Departments.DTOs;
using CollegeERP.Application.Departments.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeERP.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    // GET: api/department
    [HttpGet]
    public async Task<ActionResult<List<DepartmentDto>>> GetAll()
    {
        var result = await _departmentService.GetAllAsync();

        return Ok(result);
    }

    // GET: api/department/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<DepartmentDto>> GetById(int id)
    {
        var result = await _departmentService.GetByIdAsync(id);

        return Ok(result);
    }

    // POST: api/department
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDepartmentDto request)
    {
        var id = await _departmentService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new
            {
                Id = id,
                Message = "Department created successfully."
            });
    }

    // PUT: api/department/5
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateDepartmentDto request)
    {
        if (id != request.Id)
        {
            return BadRequest(new
            {
                Message = "Route id and request id do not match."
            });
        }

        await _departmentService.UpdateAsync(request);

        return Ok(new
        {
            Message = "Department updated successfully."
        });
    }

    // DELETE: api/department/5
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _departmentService.DeleteAsync(id);

        return Ok(new
        {
            Message = "Department deleted successfully."
        });
    }

    // GET: api/department/search?search=cse
    [HttpGet("search")]
    public async Task<ActionResult<List<DepartmentDto>>> Search(
        [FromQuery] string search)
    {
        var result = await _departmentService.SearchAsync(search);

        return Ok(result);
    }

    // GET: api/department/paged?pageNumber=1&pageSize=10
    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<DepartmentDto>>> GetPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? sortColumn = "Name",
        [FromQuery] bool ascending = true)
    {
        var result = await _departmentService.GetPagedAsync(
            pageNumber,
            pageSize,
            search,
            sortColumn,
            ascending);

        return Ok(result);
    }
}