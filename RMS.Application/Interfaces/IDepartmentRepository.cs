using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using RMS.Application.DTOs.Departments;

namespace RMS.Application.Interfaces
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();

        Task<Department?> GetByIdAsync(Guid departmentId);

        Task<Department> AddAsync(Department department);

        Task UpdateAsync(Department department);

        Task<bool> ExistByNameAsync(string departmentName, Guid? excludeDepartmentId = null);
    }
}
