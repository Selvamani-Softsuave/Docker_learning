using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management.Data.Model
{
    public class Employee
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string EmailId { get; set; } = null!;

        public bool IsFirstLogin { get; set; }

        public long MobileNumber { get; set; }

        public bool? IsActive { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
