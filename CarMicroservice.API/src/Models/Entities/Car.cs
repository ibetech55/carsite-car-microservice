namespace CarMicroservice.API.src.Models.Entities
{
    public class Car : Base
    {
        public required string MakeName { get; set; }

        public required string ModelName { get; set; }

        public required string BodyType { get; set; }

        public string? Version { get; set; }

        public required int Price { get; set; }

        public required int Mileage { get; set; }

        public required int Year { get; set; }

        public required Guid UserId { get; set; }

        public required string CarCode { get; set; }

        public required Guid AddressId { get; set; }

        public required string VehicleIdentidficationNumber { get; set; }

        public required string ExteriorColor { get; set; }

        public required string ExteriorColorCode { get; set; }


        public required string InteriorColor { get; set; }

        public required string InteriorColorCode { get; set; }


        public required string Condition { get; set; }

        public required int NumberOwners { get; set; }

        public required bool Accident { get; set; }

        public required string Drivetrain { get; set; }

        public required string Engine { get; set; }

        public required string SellerNotes { get; set; }

        public required bool Active { get; set; }

        public required bool CleanHistoryReport { get; set; }

        public required bool HasIssue { get; set; }

        public required int NumberKeys { get; set; }

        public required bool HasPayments { get; set; }

        public required string Status { get; set; }

        public List<CarImage>? Images { get; set; }

        public User? User { get; set; }

        public Address? Address { get; set; }

        public List<CarFeature>? CarFeature { get; set; }
    }
}
