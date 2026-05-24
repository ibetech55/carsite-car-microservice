using CarMicroservice.API.src.Models.Dtos.Car;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;
using CarMicroservice.API.src.Services.Interfaces;

namespace CarMicroservice.API.src.Services
{
    public class CarService : ICarService
    {
        private readonly ICarRepository _CarRepository;
        private readonly ICarFeatureRepository _CarFeatureRepository;
        private readonly IAddressRepsoitory _AddressRepsoitory;

        public CarService(ICarRepository CarRepository, ICarFeatureRepository CarFeatureRepository, IAddressRepsoitory AddressRepsoitory)
        {
            this._CarRepository = CarRepository;
            this._CarFeatureRepository = CarFeatureRepository;
            this._AddressRepsoitory = AddressRepsoitory;
        }

        public async Task<bool> CreaateCar(CreateCarRequestBody requestBody)
        {
            var addressResult = await this._AddressRepsoitory.CreateAddressAsync(new Address
            {
                City = requestBody.Address.City,
                State = requestBody.Address.State,
                ZipCode = requestBody.Address.ZipCode,
                Street  = requestBody.Address.StreetAddress
            });

            var carResult = await this._CarRepository.CreateCarAsync(new Car { 
                MakeName = requestBody.MakeName,
                ModelName = requestBody.ModelName,
                BodyType = requestBody.BodyType,
                Version = "",
                Price = requestBody.Price,
                Mileage = requestBody.Mileage,
                Year = requestBody.Year,
                UserId = Guid.Parse("b9d356ee-54b2-4bc9-bcb1-b611fa9418fb"),
                CarCode = "TEST-CODE",
                AddressId = addressResult.Id,
                VehicleIdentidficationNumber = requestBody.Vin,
                ExteriorColor = requestBody.ExteriorColor,
                ExteriorColorCode = requestBody.ExteriorColorCode,
                InteriorColor = requestBody.InteriorColor,
                InteriorColorCode = requestBody.InteriorColorCode,
                Condition = requestBody.Condition,
                NumberOwners = requestBody.NumberOwners,
                NumberKeys = requestBody.NumberKeys,
                HasPayments = requestBody.HasPayments,
                Status = "submitted",
                HasIssue = requestBody.HasIssues,
                Accident = requestBody.Accident,
                Drivetrain = requestBody.Drivetrain,
                Engine = requestBody.Engine,
                SellerNotes = requestBody.Comment,
                CleanHistoryReport = requestBody.History,
                Active = false
            });

            return true;
        }
    }
}
