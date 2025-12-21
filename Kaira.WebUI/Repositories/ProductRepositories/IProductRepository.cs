using Kaira.WebUI.DTOs.ProductDtos;

namespace Kaira.WebUI.Repositories.ProductRepositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<ResultProductDto>> GetAllAsync();

        Task<UpdateProductDto?> GetByIdAsync(int id);

        Task CreateAsync(CreateProductDto productdto);

        Task UpdateAsync(UpdateProductDto productdto);

        Task DeleteAsync(int id);

        Task<List<ResultProductDto>> GetLastAddedProductsAsync(int take);

    }
}
