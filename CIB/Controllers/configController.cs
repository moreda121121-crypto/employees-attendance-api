using CIB.model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace CIB.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class configController : ControllerBase
    {
        private readonly IConfiguration configuration;
      //  private readonly Ataop ataop;

        public configController(IConfiguration configuration )
        {
            this.configuration = configuration;
            //this.ataop = ataop;
        }
        [HttpPost]
        public  IActionResult con()
        {
            var con = new
            {
                Allow = configuration["AllowedHosts"]

            };
          return  Ok(con);

        }
    }
}
