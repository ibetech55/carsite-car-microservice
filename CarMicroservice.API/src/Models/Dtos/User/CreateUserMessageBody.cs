namespace CarMicroservice.API.src.Models.Dtos.User
{
    public class CreateUserMessageBody
    {
        public required Guid UserId { get; set; }

        public required string Email { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? DealershipName { get; set; }

        public required string UserCode { get; set; }

        public required string PhoneNumber { get; set; }

        public required string UserType { get; set; }

        public required bool Active { get; set; }
    }
}
