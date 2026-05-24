namespace CarMicroservice.API.src.Models.Entities
{
    public class FeatureCategory : Base
    {
        public required string CategoryName { get; set; }

        public required bool Active { get; set; }

        public required int Position { get; set; }

        public List<Feature>? Feature { get; set; }
    }
}
