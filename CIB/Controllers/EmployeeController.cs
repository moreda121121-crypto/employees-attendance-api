using System.IO;
using CIB.Data;
using CIB.model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using static System.Net.Mime.MediaTypeNames;

namespace CIB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly dbcontext _db;

        public EmployeeController(dbcontext db)
        {
            _db = db;
        }
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetEmployee()
        {
            var em = await _db.Set<Employee>().ToListAsync();
           
            return Ok(em);

        }
        [HttpPost]
        public async Task<IActionResult> postemployee([FromForm ]EmployeesDIO employeesdio  )
        {
            using var stream = new MemoryStream();
            ;
            if (employeesdio.image != null)
            {
              
                await employeesdio.image.CopyToAsync(stream);
               
            }
            var employee = new Employee
            {  
                name = employeesdio.name,
                salary = employeesdio.salary,
                departmentID = employeesdio.departmentID,
                Role = employeesdio.Role,
                image = stream.ToArray()
            };


            await _db.Set<Employee>().AddAsync(employee);
            
            _db.SaveChanges();
            return Ok(employee);
        }
        [HttpPut]
        public async Task<IActionResult> update(Employee employee)
        {
            var updated = await _db.Set<Employee>().FindAsync(employee.id);
            updated.id = employee.id;
            updated.name = employee.name;
            updated.salary = employee.salary;
            if (updated == null)
            {
                return NotFound($"Not found  id = {updated.id}");
            }
            _db.SaveChanges();
            return Ok(updated);
        }
        [HttpDelete]
        
        public async Task<IActionResult> deleteEMPLOYEE(int id)
        {
            var delete = await _db.Set<Employee>().FindAsync(id);
            _db.Set<Employee>().Remove(delete);

            await _db.SaveChangesAsync();
            return Ok(delete);


        }
        [HttpGet("id")]
        public async Task<IActionResult> onemployee(int id)
        {


            var em = await _db.Set<Employee>().SingleOrDefaultAsync(x => x.id == id);
            _db.SaveChanges();
            return Ok(em);

        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> p([FromBody] JsonPatchDocument<Employee> em, [FromRoute] int id)
        {
            var e = await _db.Set<Employee>().SingleOrDefaultAsync(x => x.id == id);



            em.ApplyTo(e);
            await _db.SaveChangesAsync();
            return Ok(e);
        }


    }
}
