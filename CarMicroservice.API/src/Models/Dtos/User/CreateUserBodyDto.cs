namespace CarMicroservice.API.src.Models.Dtos.User
{
    public class CreateUserBodyDto
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? DealershipName { get; set; }

        public required string Email { get; set; }

        public required string UserId { get; set; }

        public required string PhoneNumber { get; set; }

        public required string UserType { get; set; }
    }
}
