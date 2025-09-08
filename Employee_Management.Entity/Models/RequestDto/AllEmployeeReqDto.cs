using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management.Entity.Models.RequestDto
{
    public class AllEmployeeReqDto
    {
       public int Id { get; set; }
        public string? Name { get; set; }

        public string EmailId { get; set; } = null!;

        public long MobileNumber { get; set; }

    }
}
