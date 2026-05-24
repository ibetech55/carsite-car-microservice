namespace CarMicroservice.API.src.Models.Entities
{
    public class User : Base
    {
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? DealearshipName { get; set; }

        public required string Email { get; set; }

        public required string UserId { get; set; }

        public required string UserCode { get; set; }

        public required string PhoneNumber { get; set; }

        public required string UserType { get; set; }

        public required bool Active { get; set; }

        public List<Car>? Car { get; set; }
    }
}
