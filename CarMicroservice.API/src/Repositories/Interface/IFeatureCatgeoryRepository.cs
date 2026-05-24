using CarMicroservice.API.src.Models.Entities;

namespace CarMicroservice.API.src.Repositories.Interface
{
    public interface IFeatureCatgeoryRepository
    {
        public Task<List<FeatureCategory>> FindFeatureCategoryAsync();
    }
}
