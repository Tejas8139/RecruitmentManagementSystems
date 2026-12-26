using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace RMS.Application.DTOs.Jobs
{
    public class UpdateJobRequest
    {

        public string Title { get;  set; } = string.Empty;

        public string Description { get;  set; } = string.Empty;

        public Guid DepartmentId { get;  set; }

        public string Location { get;  set; } = string.Empty;

        public int MinimumExperience { get;  set; }

        public int MaximumExperience { get;  set; }


    }
}
