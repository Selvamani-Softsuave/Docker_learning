using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management.Data.Model;

namespace Employee_Management.Data.Implements
{
    internal class Sample
    {
        public static void Main(string[] args)
        {
            List<Employee> list = new List<Employee>();
            list.OrderByDescending(x => x.UpdatedAt);
            
     
        }
        
       
        

    }
}
