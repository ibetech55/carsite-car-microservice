using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Repositories.Interface
{
    public interface IAddressRepsoitory
    {
        public Task<Address> CreateAddressAsync(Address address);
    }
}
