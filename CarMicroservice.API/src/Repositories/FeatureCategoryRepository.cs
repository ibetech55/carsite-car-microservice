using CarMicroservice.API.src.Data;
using CarMicroservice.API.src.Models.Entities;
using CarMicroservice.API.src.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace CarMicroservice.API.src.Repositories
{
    public class FeatureCategoryRepository : IFeatureCatgeoryRepository
    {
        private readonly DatabaseContext _DatabaseContext;
        public FeatureCategoryRepository(DatabaseContext DatabaseContext)
        {
            this._DatabaseContext = DatabaseContext;
        }

        public async Task<List<FeatureCategory>> FindFeatureCategoryAsync()
        {
            var result = await this._DatabaseContext.FeatureCategory
                                .Select(data => new FeatureCategory
                                {
                                    Id = data.Id,
                                    CategoryName = data.CategoryName,
                                    Active = data.Active,
                                    Position = data.Position,
                                    Feature = data.Feature
                                })
                                .ToListAsync();

            return result;

        }
    }
}
