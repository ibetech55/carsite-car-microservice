using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Repositories.Interface
{
    public interface IUserRepository
    {
        public Task CreateUserAsync(User user);

        public Task<List<User>> FindUsersAsync();
    }
}
