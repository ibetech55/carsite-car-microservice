using CarMicroservice.API.src.Data;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;

namespace CarMicroservice.API.src.Repositories
{
    public class CarFeatureRepository : ICarFeatureRepository
    {
        private DatabaseContext _DatabaseContext;
        public CarFeatureRepository(DatabaseContext DatabaseContext)
        {
            this._DatabaseContext = DatabaseContext;
        }
        public async Task<CarFeature> CreateCarFeature(CarFeature carFeature)
        {
            try
            {
                var res = await this._DatabaseContext.CarFeature.AddAsync(carFeature);
                await this._DatabaseContext.SaveChangesAsync();

                return res.Entity;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
