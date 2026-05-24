using CarMicroservice.API.src.Models.Dtos.User;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;
using CarMicroservice.API.src.Services.Interfaces;
using System.Text.Json;

namespace CarMicroservice.API.src.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _UserRepository;

        public UserService(IUserRepository UserRepository)
        {
            this._UserRepository = UserRepository;
        }
        public async Task CreateUser(string messageData)
        {

            var userData = JsonSerializer.Deserialize<CreateUserMessageBody>(
                messageData, 
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });

            if(userData != null)
            {
                Console.WriteLine($"{messageData}-444444");

                string firstname = "";
                string lastname = "";
                string dealershipName = "";

                if (userData.FirstName != null)
                {
                    firstname = userData.FirstName;
                }


                if (userData.LastName != null)
                {
                    lastname = userData.LastName;
                }


                if (userData.DealershipName != null)
                {
                    dealershipName = userData.DealershipName;
                }

                var newUser = new User()
                {
                    UserId = userData.UserId.ToString(),
                    Email = userData.Email,
                    UserCode = userData.UserCode,
                    UserType = userData.UserType,
                    PhoneNumber = userData.PhoneNumber,
                    Active = userData.Active,
                    FirstName = firstname != "" ? userData.FirstName : null,
                    LastName = lastname != "" ? userData.LastName : null,
                    DealearshipName = dealershipName != "" ? userData.DealershipName : null,
                };

                await this._UserRepository.CreateUserAsync(newUser);
                Console.WriteLine($"User created sucessfully - {messageData}-123");

            }
            else
            {
                Console.WriteLine("Error");
            }

        }

        public async Task<List<User>> FindUsers()
        {
            var data = await this._UserRepository.FindUsersAsync();
            return data;
        }
    }
}
