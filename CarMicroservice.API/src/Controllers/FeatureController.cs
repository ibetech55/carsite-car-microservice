using CarMicroservice.API.src.Services;
using CarMicroservice.API.src.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarMicroservice.API.src.Controllers
{
    [ApiController]
    [Route("api/car-microservice/features")]
    public class FeatureController : Controller
    {
        public readonly IFeatureCategoryService _FeatureCategoryService;
        public FeatureController(IFeatureCategoryService FeatureCategoryService)
        {
            this._FeatureCategoryService = FeatureCategoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetFeatures()
        {
            var data = await this._FeatureCategoryService.FindFeatures();
            return Ok(data);
        }
    }
}
