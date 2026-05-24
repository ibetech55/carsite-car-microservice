using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Repositories.Interface
{
    public interface ICarImageRepository
    {
        public Task<CarImage> CreateDefaultCarImageAsync(CarImage carImage);

        public Task<bool> CreateCarImagesAsync(List<CarImage> carImages);
    }
}
