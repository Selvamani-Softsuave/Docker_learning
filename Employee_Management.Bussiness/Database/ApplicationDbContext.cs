using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management.Data.Model;
using Employee_Management.Entity.Models.RequestDto;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management.Data.Database
{
    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) 
        { 
        }
        //public DbSet<Employee> EmployeeDb { get; set; }
        public virtual DbSet<Employee> EmployeeManagement { get; set; }
    }
}
