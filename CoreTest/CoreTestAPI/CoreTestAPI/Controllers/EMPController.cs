using CoreTestAPI.Repositores;
using CoreTestAPI.Model;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using System.Diagnostics.Metrics;

namespace CoreTestAPI.Controllers
{
    // public class WeatherForecastController : ControllerBase

    //[ApiController]
    //[Route("[controller]")]   

    [ApiController]
    //[Route("api/[EMP]")]
    [Route("[controller]")]
    public class EMPController : Controller  
    {
        private readonly IEmp Repositores; 
        public EMPController(IEmp Repositores) 
        { 
            this.Repositores = Repositores;
        }

        [HttpGet(Name = "Empkalai")]
        public async Task<IActionResult> Get(int empid)
        {
            var query = await Repositores.Find(empid);
            if (query == null)
            {
                return NotFound();
            }
            // return View(query);
            return Ok(query);
        }


    }



    

   
}
