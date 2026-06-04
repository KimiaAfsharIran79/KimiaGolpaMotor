using Microsoft.AspNetCore.Mvc;
using DomainModel.Models;
using System.Linq;

namespace GolpaMotor.Controllers
{
    [Route("api/location")]
    [ApiController]
    public class LocationApiController : ControllerBase
    {
        private readonly GolpaMotorDbContext _db;

        public LocationApiController(GolpaMotorDbContext db)
        {
            _db = db;
        }

        [HttpGet("provinces")]
        public IActionResult Provinces()
        {
            var list = _db.Provinces.Select(p => new { provinceID = p.ProvinceID, name = p.Name }).ToList();
            return Ok(list);
        }

        [HttpGet("cities/{provinceId:int}")]
        public IActionResult Cities(int provinceId)
        {
            var list = _db.Cities.Where(c => c.ProvinceID == provinceId).Select(c => new { cityID = c.CityID, name = c.Name }).ToList();
            return Ok(list);
        }
    }
}
