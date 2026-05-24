using CarMicroservice.API.src.Models.Dtos.FeatureCategory;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;
using CarMicroservice.API.src.Services.Interfaces;

namespace CarMicroservice.API.src.Services
{
    public class FeatureCategoryService : IFeatureCategoryService
    {
        private readonly IFeatureCatgeoryRepository _FeatureCategoryRepository;
        public FeatureCategoryService(IFeatureCatgeoryRepository FeatureCategoryRepository)
        {
            this._FeatureCategoryRepository = FeatureCategoryRepository;
        }
        public async Task<List<FeatureListDto>> FindFeatures()
        {
            List<FeatureListDto> dataArr = new List<FeatureListDto>();
            var result = await this._FeatureCategoryRepository.FindFeatureCategoryAsync();

            foreach (var res in result)
            {
                dataArr.Add(new FeatureListDto
                {
                    Category = res.CategoryName,
                    Position = res.Position,
                    Features = res?.Feature != null ? this.mapFeatures(res.Feature) : []
                });
            }

            return dataArr;
        }

        private List<FeatureItemDto> mapFeatures(List<Feature> features)
        {
            return features
                    .Select(f => new FeatureItemDto { Active = f.Active, FeatureCode = f.FeatureCode, FeatureName = f.FeatureName })
                    .ToList();
        }
    }
}
