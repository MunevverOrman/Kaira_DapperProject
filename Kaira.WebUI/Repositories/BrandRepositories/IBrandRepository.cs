using Kaira.WebUI.DTOs.BrandDtos;

namespace Kaira.WebUI.Repositories.BrandRepositories
{
    public interface IBrandRepository
    {
        Task<IEnumerable<ResultBrandDto>> GetAllAsync();
        Task<UpdateBrandDto?> GetByIdAsync(int id);
        Task CreateAsync(CreateBrandDto dto);
        Task UpdateAsync(UpdateBrandDto dto);
        Task DeleteAsync(int id);
        Task<IEnumerable<ResultBrandDto>> GetAllActiveAsync();
    }
}
