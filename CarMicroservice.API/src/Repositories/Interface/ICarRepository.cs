using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Repositories.Interface
{
    public interface ICarRepository
    {
        public  Task<Car> CreateCarAsync(Car car);

        public Task<Car> FindCarAsync(string CarCode);

        public Task<List<Car>> FindCarsAsync();
    }
}
