using RMS.Application.DTOs.Departments;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _departmentRepository;
        public DepartmentService(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }

        public async Task<IEnumerable<DepartmentResponse>> GetAllDepartmentsAsync()
        {
            // Step 1: Get all departments from repository
            var departments = await _departmentRepository.GetAllAsync();

            // Step 2: Convert entities into DTOs
            var departmentResponses = departments.Select(department => new DepartmentResponse
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive
            });

            // Step 3: Return the response
            return departmentResponses;
        }
        public async Task<DepartmentResponse> GetDepartmentByIdAsync(Guid departmentId)
        {
            // Step 1: Get the department by ID from repository
            var department = await _departmentRepository.GetByIdAsync(departmentId);

            //Step 2: Convert entity into DTO
            var departmentResponse = new DepartmentResponse
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive
            };
            return departmentResponse;
        }
        public async Task<DepartmentResponse> CreateDepartmentAsync(CreateDepartmentRequest request)
        {
            var NewDept = await _departmentRepository.AddAsync(new Department
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                IsActive = true
            });

            var departmentResponse = new DepartmentResponse
            {
                Id = NewDept.Id,
                Name = NewDept.Name,
                Description = NewDept.Description,
                IsActive = NewDept.IsActive
            };
            return departmentResponse;
        }

        public async Task<DepartmentResponse> UpdateDepartmentAsync( Guid departmentId, UpdateDepartmentRequest request)
        {
            var department = await _departmentRepository.GetByIdAsync(departmentId);

            if (department == null)
            {
                throw new Exception("Department not found");
            }

            department.Name = request.Name;
            department.Description = request.Description;
            department.IsActive = request.IsActive;

            await _departmentRepository.UpdateAsync(department);

            return new DepartmentResponse
            {
                Id = department.Id,
                Name = department.Name,
                Description = department.Description,
                IsActive = department.IsActive
            };
        }
        public async Task<bool> DeactivateDepartmentAsync(Guid id)
        {
            var department = await _departmentRepository.GetByIdAsync(id);

            if (department == null)
            {
                return false;
            }

            department.IsActive = false;

            await _departmentRepository.UpdateAsync(department);

            return true;
        }   




    }
}
