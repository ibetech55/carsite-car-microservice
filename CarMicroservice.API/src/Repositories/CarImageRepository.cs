using CarMicroservice.API.src.Data;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;

namespace CarMicroservice.API.src.Repositories
{
    public class CarImageRepository : ICarImageRepository
    {
        private DatabaseContext _DatabaseContext;
        public CarImageRepository(DatabaseContext DatabaseContext)
        {
            this._DatabaseContext = DatabaseContext;
        }

        public async Task<CarImage> CreateDefaultCarImageAsync(CarImage carImage)
        {
            try
            {
                var res = await this._DatabaseContext.CarImage.AddAsync(carImage);
                await this._DatabaseContext.SaveChangesAsync();

                return res.Entity;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }

        public async Task<CarImage> CreateCarImage(CarImage carImage)
        {
            try
            {
                var res = await this._DatabaseContext.CarImage.AddAsync(carImage);
                await this._DatabaseContext.SaveChangesAsync();

                return carImage;

            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> CreateCarImagesAsync(List<CarImage> carImages)
        {
            try
            {
                await this._DatabaseContext.CarImage.AddRangeAsync(carImages);
                await this._DatabaseContext.SaveChangesAsync();

                return true;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
