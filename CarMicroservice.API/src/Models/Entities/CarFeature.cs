namespace CarMicroservice.API.src.Models.Entities
{
    public class CarFeature : Base
    {
        public required Guid CarId { get; set; }

        public required Guid FeatureId { get; set; }

        public required bool? Active { get; set; }

        public Car? Car { get; set; }

        public Feature? Feature { get; set; }
    }
}
