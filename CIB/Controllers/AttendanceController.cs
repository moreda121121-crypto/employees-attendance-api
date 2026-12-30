using CIB.Data;

using CIB.model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CIB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly dbcontext dbcontext;

        public AttendanceController(dbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpPost("check")]
        public async Task<IActionResult> Check(int id)
        {
            // 1. تأكد إن الموظف موجود
            var employee = await dbcontext.Set<Employee>().FindAsync(id);
            if (employee == null)
            {
                return NotFound($"لا يوجد موظف بالرقم: {id}");
            }

            // 2. تحقق إذا كان الموظف قد سجل حضوره مسبقاً ولم يسجل خروجه
            var existingAttendance = await dbcontext.Set<Attendance>()
                .FirstOrDefaultAsync(a => a.EmployeeID == id && a.EmployeeID == null);

            if (existingAttendance != null)
            {
                return BadRequest($"الموظف {employee.name} بالفعل حاضر ولم يسجل خروجه.");
            }

            // 3. سجل حضور جديد
            var newAttendance = new Attendance
            {
                EmployeeID = id,
                ispresent = true,
                Checkintime = DateTime.Now
            };

            await dbcontext.Set<Attendance>().AddAsync(newAttendance);
            await dbcontext.SaveChangesAsync();

            // 4. رجع رسالة
            return Ok($"الموظف {employee.name} حضر");
        }
        [HttpGet("attendance/{id}")]
        public async Task<IActionResult> GetAttendanceForEmployee(int id)
        {
            var employee = await dbcontext.Set<Employee>().FindAsync(id);
            if (employee == null)
                return NotFound($"لا يوجد موظف بالرقم: {id}");

            var attendances = await dbcontext.Set<Attendance>()
                .Where(a => a.EmployeeID == id)
                .OrderByDescending(a => a.Checkintime)
                .ToListAsync();

            return Ok(attendances);
        }

    }
}
