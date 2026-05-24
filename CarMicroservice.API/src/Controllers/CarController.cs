using CarMicroservice.API.src.Models.Dtos.Car;
using CarMicroservice.API.src.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarMicroservice.API.src.Controllers
{
    [ApiController]
    [Route("api/car-microservice")]
    public class CarController : ControllerBase
    {
        private readonly ICarService _CarService;
        public CarController(ICarService CarService)
        {
            this._CarService = CarService;
        }

        [HttpGet]
        public IActionResult GetCars()
        {
            return Ok();
        }

        [HttpPost]
        public async Task<IActionResult> CreateCar(CreateCarRequestBody requestBody)
        {
            var res = await this._CarService.CreaateCar(requestBody);

            return Ok(res);
        }

        [HttpPut("{carCode}")]
        public IActionResult Updatecar(string carCode)
        {
            return Ok();
        }

        [HttpPost("{carCode}")]
        public IActionResult GetCarByCarCode(string carCode)
        {
            return Ok();
        }

        [HttpDelete("{carCode}")]
        public IActionResult DeleteCar(string carCode)
        {
            return Ok();
        }
    }
}
