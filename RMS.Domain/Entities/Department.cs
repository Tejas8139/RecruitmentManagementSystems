using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace RMS.Domain.Entities;

[Index(nameof(Name), IsUnique = true)]
public class Department
{
    [Key]
    public Guid Id { get;  set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(250)]
    public string? Description { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public Department()
    {
    }

    public Department(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Department name is required.",nameof(name));

        Id = Guid.NewGuid();
        Name = name.Trim();
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Department name is required.",nameof(newName));

        Name = newName.Trim();
    }
}