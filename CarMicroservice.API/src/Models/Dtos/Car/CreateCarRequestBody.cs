using CarMicroservice.API.src.Models.Dtos.Address;

namespace CarMicroservice.API.src.Models.Dtos.Car
{
    public class CreateCarRequestBody
    {
        public required string MakeName { get; set; }
        public required string ModelName { get; set; }

        public required int Year { get; set; }

        public required string ExteriorColor { get; set; }

        public required string InteriorColor { get; set; }

        public required string ExteriorColorCode { get; set; }

        public required string InteriorColorCode { get; set; }

        public required string Drivetrain { get; set; }

        public required string Transmission { get; set; }

        public required string Engine { get; set; }

        public required int Mileage { get; set; }

        public required AddressRequestBody Address { get; set; }

        public required int NumberOwners { get; set; }

        public required bool HasPayments { get; set; }

        public required int NumberKeys { get; set; }

        public required int Price { get; set; }

        public required string Condition { get; set; }

        public required bool Accident { get; set; }

        public required bool History { get; set; }

        public required bool HasIssues { get; set; }

        public required List<string> FeatureCodes { get; set; }

        public required string Comment { get; set; }

        public required string Vin { get; set; }

        public required string SubmitType { get; set; }

        public required string BodyType { get; set; }

    }
}
