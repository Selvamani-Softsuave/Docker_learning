using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management.Entity.Models.ResponseDto
{
    public class UpdateDto
    {

        public int Id { get; set; }

        public string? Name { get; set; }

        public string EmailId { get; set; } = null!;

        public long MobileNumber { get; set; }

        public bool? IsActive { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

    }
}
