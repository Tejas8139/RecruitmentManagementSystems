using RMS.Domain.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace RMS.Application.DTOs.Applications
{
    public class UpdateApplicationStatusRequest
    {
        [Required]
        public ApplicationStatus? Status { get; set; }
     }


    
}
