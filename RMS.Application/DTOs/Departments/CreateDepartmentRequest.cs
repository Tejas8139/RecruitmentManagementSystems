using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Application.DTOs.Departments
{
    public class CreateDepartmentRequest
    {
        [Key]
        public Guid Id { get; private set; }

        [Required, MaxLength(100)]
        public string Name { get;  set; } = string.Empty;

        [MaxLength(250)]
        public string? Description { get;  set; } = string.Empty;

        public bool IsActive { get;  set; } = true;
    }
}
