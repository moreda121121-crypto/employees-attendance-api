using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CIB.model
{
    public class Employee
    {
        [Key]
        public  int id { get; set; }
        public string  name { get; set; }
        public required int salary { get; set; }
        public string Role { get; set; }
        public string? Password { get; set; }

        public byte[]? image { get; set; }
       



        public int departmentID { get; set; }
    }
}
