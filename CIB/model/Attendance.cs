using System.ComponentModel.DataAnnotations;

namespace CIB.model
{
    public class Attendance
    {
        [Key]
        public int AttendanceId { get; set; }
        public int EmployeeID { get; set; }
        public DateTime Checkintime { get; set; }
        public DateTime? checkouttime { get; set; }
        public Employee Employee { get; set; }
        public bool ispresent { get; set; }
    }
}
