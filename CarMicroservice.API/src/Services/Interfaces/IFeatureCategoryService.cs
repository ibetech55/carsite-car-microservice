using CarMicroservice.API.src.Models.Dtos.FeatureCategory;
using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Services.Interfaces
{
    public interface IFeatureCategoryService
    {
        public Task<List<FeatureListDto>> FindFeatures();
    }
}
