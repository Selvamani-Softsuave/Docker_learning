using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management.Entity.Models.ResponseDto
{
    public class AddEmployeeDto
    {
        [Required]
        public string? Name { get; set; }

        public string EmailId { get; set; } = null!;

        public long MobileNumber { get; set; }
    }
}
