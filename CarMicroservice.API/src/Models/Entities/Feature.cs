namespace CarMicroservice.API.src.Models.Entities
{
    public class Feature : Base
    {
        public required string FeatureName { get; set; }

        public required string Active { get; set; }

        public required string FeatureCode { get; set; }

        public required Guid FeatureCategoryId { get; set; }

        public FeatureCategory? FeatureCategory { get; set; }

        public List<CarFeature>? CarFeature {  get; set; }
    }
}
