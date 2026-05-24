using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Models.Dtos.FeatureCategory
{
    public class FeatureListDto
    {
        public required string Category { get; set; }

        public required int Position { get; set; }

        public required List<FeatureItemDto> Features { get; set; }
    }
}
