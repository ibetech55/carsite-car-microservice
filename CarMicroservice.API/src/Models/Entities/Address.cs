namespace CarMicroservice.API.src.Models.Entities
{
    public class Address : Base
    {
        public required string City { get; set; }

        public required string State { get; set; }

        public required string ZipCode { get; set; }

        public required string Street { get; set; }

        public Car? Car { get; set; }
    }
}
