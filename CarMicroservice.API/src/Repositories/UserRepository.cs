using CarMicroservice.API.src.Data;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace CarMicroservice.API.src.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DatabaseContext _DatabaseContext;
        public UserRepository(DatabaseContext DatabaseContext)
        {
            this._DatabaseContext = DatabaseContext;
        }

        public async Task CreateUserAsync(User user)
        {
            try
            {
                await this._DatabaseContext.AddAsync(user);
                await this._DatabaseContext.SaveChangesAsync();
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<List<User>> FindUsersAsync()
        {
            try
            {
                var data = await this._DatabaseContext.User
                                         .Select(m => new User
                                         { 
                                            Id = m.Id,
                                            FirstName = m.FirstName,
                                            LastName = m.LastName,
                                            Email = m.Email,
                                            UserCode = m.UserCode,
                                            UserType = m.UserType,
                                            Active = m.Active,
                                            DealearshipName = m.DealearshipName,
                                            UserId = m.UserId,
                                            PhoneNumber = m.PhoneNumber,
                                            DateCreated = m.DateCreated,
                                            DateDeleted = m.DateDeleted,
                                            DateUpdated = m.DateUpdated,
                                         })
                                        .ToListAsync();
                return data;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
