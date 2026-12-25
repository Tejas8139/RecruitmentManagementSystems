using Microsoft.EntityFrameworkCore;
using RMS.Application.Interfaces;
using RMS.Domain.Entities;
using RMS.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Infrastructure.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly ApplicationDbContext _context;

        public DepartmentRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        //public async Task<Department> AddAsync(Department department)
        //{
        //    //var entityEntry =
        //    _context.Departments.Add(department);
        //    //_context.Departments.Add(department);
        //    return await _context.SaveChangesAsync();
        //    //return department;
        //}
        public async Task<Department> AddAsync(Department department)
        {
            _context.Departments.AddAsync(department);

            await _context.SaveChangesAsync();

            return department;
        }
        public async Task<bool> ExistByNameAsync(string departmentName, Guid? excludeDepartmentId = null)
        {
             bool exists = await _context.Departments.AnyAsync(d => d.Name == departmentName &&
             (!excludeDepartmentId.HasValue || d.Id != excludeDepartmentId.Value));

            return exists;
         }


        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await _context.Departments.AsNoTracking().ToListAsync();
        }

        public async Task<Department> GetByIdAsync(Guid departmentId)
        {
            return await _context.Departments.FindAsync(departmentId);
        }

        public async Task UpdateAsync(Department department)
        {
            //var existingDepartment = await _context.Departments.FindAsync(department.Id);
            //if (existingDepartment == null)
            //{
            //    throw new Exception($"Department with ID {department.Id} not found.");
            //}

            //// Update the existing department with the new values
            //existingDepartment.Name = department.Name;
            //existingDepartment.Description = department.Description;
            //existingDepartment.IsActive = department.IsActive;

            await _context.SaveChangesAsync();
        }
    }
}
