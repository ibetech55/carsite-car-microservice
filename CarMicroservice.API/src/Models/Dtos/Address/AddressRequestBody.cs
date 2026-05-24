namespace CarMicroservice.API.src.Models.Dtos.Address
{
    public class AddressRequestBody
    {
        public required string StreetAddress { get; set; }

        public required string City { get; set; } 
        
        public required string State { get; set; }

        public required string ZipCode { get; set; }
    }
}
