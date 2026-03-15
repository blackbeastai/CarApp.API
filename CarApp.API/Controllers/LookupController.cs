using CarApp.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CarApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LookupController : ControllerBase
    {
        private readonly ILookupService _lookupService;
        public LookupController(ILookupService lookupService) =>
            _lookupService = lookupService;


        [HttpGet("brands")]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _lookupService.GetBrandsAsync();
            return Ok(brands);
        }
        [HttpGet("carClasses")]
        public async Task<IActionResult> GetCarClasses()
        {
            var classes = await _lookupService.GetCarClassesAsync();
            return Ok(classes);
        }
    }
}
