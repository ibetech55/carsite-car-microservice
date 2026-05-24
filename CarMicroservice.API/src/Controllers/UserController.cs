using CarMicroservice.API.src.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CarMicroservice.API.src.Controllers
{
    [ApiController]
    [Route("car-microservice/user")]
    public class UserController : Controller
    {
        private readonly IUserService _UserService;
        public UserController(IUserService UserService)
        {
            this._UserService = UserService;
        }

        [HttpGet("get-users")]
        public async Task<IActionResult> GetUsers()
        {
            var data = await this._UserService.FindUsers();
            return Ok(data);
        }
    }
}
