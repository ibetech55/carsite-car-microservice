using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Repositories.Interface
{
    public interface ICarFeatureRepository
    {
        public Task<CarFeature> CreateCarFeature(CarFeature carFeature);
    }
}
