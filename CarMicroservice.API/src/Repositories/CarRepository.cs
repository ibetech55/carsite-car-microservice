using CarMicroservice.API.src.Data;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace CarMicroservice.API.src.Repositories
{
    public class CarRepository : ICarRepository
    {
        private DatabaseContext _DatabaseContext;
        public CarRepository(DatabaseContext DatabaseContext)
        {
            this._DatabaseContext = DatabaseContext;
        }
        public async Task<Car> CreateCarAsync(Car car)
        {
            try
            {
                var res = await this._DatabaseContext.Car.AddAsync(car);
                await this._DatabaseContext.SaveChangesAsync();

                return res.Entity;
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }

        public Task<Car> FindCarAsync(string CarCode)
        {
            throw new NotImplementedException();
        }

        public Task<List<Car>> FindCarsAsync()
        {
            throw new NotImplementedException();
        }
    }
}
