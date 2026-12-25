using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RMS.Application.DTOs.Departments;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;

namespace RecruitmentManagementSystem.API.Controllers
{

    public class DepartmentsController : CustomControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet("")]
        public async Task<ActionResult<IEnumerable<DepartmentResponse>>> GetAllDepartmentsAsync()
        {
            var departments = await _departmentService.GetAllDepartmentsAsync();
            if (departments == null || !departments.Any())
            {
                return NotFound("No departments found.");
            }
            return Ok(departments);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DepartmentResponse>> GetDepartmentByIdAsync(Guid id)
        {
            var department = await _departmentService.GetDepartmentByIdAsync(id);
            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }
            return Ok(department);
        }

        [HttpPost]
        public async Task<ActionResult<DepartmentResponse>> CreateDepartmentAsync(CreateDepartmentRequest request)
        {
            var department = await _departmentService.CreateDepartmentAsync(request);

            return CreatedAtAction(nameof(GetDepartmentByIdAsync), new { id = department.Id }, department);
        }

        [HttpPut("{id}")]

        public async Task<ActionResult<DepartmentResponse>> UpdateDepartmentAsync(Guid id, UpdateDepartmentRequest request)
        {
            var department = await _departmentService.UpdateDepartmentAsync(id, request);
            if (department == null)
            {
                return NotFound($"Department with ID {id} not found.");
            }
            return Ok(department);
        }

        [HttpPatch("{id}/deactivate")]
        public async Task<IActionResult> DeactivateDepartmentAsync(Guid id)
        {
            var result = await _departmentService.DeactivateDepartmentAsync(id);

            //if (result)
            //{
            //    return NotFound($"Department with ID {id} not found.");
            //}

            return NoContent();
        }

    }
}
