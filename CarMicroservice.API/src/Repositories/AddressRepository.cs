using CarMicroservice.API.src.Data;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;

namespace CarMicroservice.API.src.Repositories
{
    public class AddressRepository : IAddressRepsoitory
    {
        private readonly DatabaseContext _DatabaseContext;
        public AddressRepository(DatabaseContext DatabaseContext)
        {
            this._DatabaseContext = DatabaseContext;
        }
        public async Task<Address> CreateAddressAsync(Address address)
        {
            var res = await this._DatabaseContext.Address.AddAsync(address);
            await this._DatabaseContext.SaveChangesAsync();

            return res.Entity;
        }
    }
}
