using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Services.Interfaces
{
    public interface IUserService
    {
        public Task CreateUser(string messageData);
        public Task<List<User>> FindUsers();
    }
}
