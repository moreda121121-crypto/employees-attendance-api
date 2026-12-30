namespace CIB.model
{
    public class EmployeesDIO
    {
        public required string name { get; set; }
        public required int salary { get; set; }
        public IFormFile? image { get; set; }
        public string Role { get; set; }
        public int departmentID { get; set; }
    }
}
