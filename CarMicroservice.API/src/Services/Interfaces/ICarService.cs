using CarMicroservice.API.src.Models.Dtos.Car;

namespace CarMicroservice.API.src.Services.Interfaces
{
    public interface ICarService
    {
        public Task<bool> CreaateCar(CreateCarRequestBody createCarRequestBody);
    }
}
