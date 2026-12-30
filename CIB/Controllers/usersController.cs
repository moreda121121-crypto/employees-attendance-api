using CIB.Data;

using CIB.model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CIB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class usersController : ControllerBase
    {
        private readonly dbcontext dbcontext;

        public usersController(dbcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }
        [HttpGet]
        public async Task<IActionResult> showallusers()
        {
            var user = await dbcontext.Set<users>().ToListAsync();
            await dbcontext.SaveChangesAsync(); 
            return Ok(user);
           
        }
        [HttpPost]
        public async Task <IActionResult > Adduser(users users )
        {
            var add = await dbcontext.Set<users>().AddAsync(users);
            await dbcontext.SaveChangesAsync();
            return Ok(users);

        }
        [HttpPut]
        public async Task<IActionResult> updateuser(users users)
        {
            var user = await dbcontext.Set<users>().FindAsync(users.Id);
            user .Id = user.Id;
            user.Name = users.Name; 
            user.Email = users.Email;   
            user.Description = users.Description;   
            user.Phone = users.Phone;
            await dbcontext.SaveChangesAsync();
            return Ok(user);
        }
        [HttpDelete]
        public async Task<IActionResult> deletuser(int id)
        {
            var de = await dbcontext.Set<users>().FindAsync(id);
            dbcontext.Set<users>().Remove(de);
            await dbcontext.SaveChangesAsync();
            return Ok(de);
        }

    }
}
