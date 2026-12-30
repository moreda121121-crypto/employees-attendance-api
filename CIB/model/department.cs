using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CIB.model
{
    public class Department
    {
        [Key]
        public int id {  get; set; }

        [MaxLength(50)]
        public string name { get; set; }    
     
        public string nots { get; set; }
       // public List<Employee> employees { get; set; }

    

    }
}
