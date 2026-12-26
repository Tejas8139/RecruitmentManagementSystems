using RMS.Application.DTOs.Departments;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Interfaces
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentResponse>> GetAllDepartmentsAsync();
        Task<DepartmentResponse> CreateDepartmentAsync(CreateDepartmentRequest request);
        Task<DepartmentResponse?> UpdateDepartmentAsync(Guid departmentId, UpdateDepartmentRequest request);
        Task<DepartmentResponse?> GetDepartmentByIdAsync(Guid departmentId);
        Task<bool> DeactivateDepartmentAsync(Guid id);
    }
}
