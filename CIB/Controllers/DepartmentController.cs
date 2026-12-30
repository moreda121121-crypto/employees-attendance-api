using CIB.Data;
using CIB.model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace CIB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly dbcontext dbcontext;

        public DepartmentController(dbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        public async Task<IActionResult> AllDEP()
        {
            var dep = await dbcontext.Set<Department>().ToListAsync();
            await dbcontext.SaveChangesAsync();
            return Ok(dep);

        }
        [HttpPost]
        public async Task<IActionResult> addDep(Department department)
        {

         var dep =  await dbcontext.Set<Department>().AddAsync(department);
          await   dbcontext.SaveChangesAsync();
            return Ok(department);

        }
        [HttpPut]
        public  async Task <IActionResult> updatedep(Department department )
        {

            var dep = await dbcontext.Set<Department>().FindAsync(department.id);
            dep.id = department.id;
            dep.name = department.name;
            dep.nots = department.nots;
            if (dep == null)
            {
                return NotFound("");
                
            }


            await dbcontext.SaveChangesAsync();
            return Ok(dep);

        }
        [HttpDelete]
     public  async Task<IActionResult> deletedep(Department department)
        {
            var del = await dbcontext.Set<Department>().FindAsync(department.id);
            dbcontext.Set<Department>().Remove(del);
            await dbcontext.SaveChangesAsync();
            return Ok(del);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> onedep( int id)
        {
            var dep = await dbcontext.Set<Department>().SingleOrDefaultAsync();
            await dbcontext.SaveChangesAsync();
            return Ok(dep);

        }

}
}
