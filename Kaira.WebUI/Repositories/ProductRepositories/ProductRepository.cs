using Dapper;
using Kaira.WebUI.Context;
using Kaira.WebUI.DTOs.ProductDtos;
using System.Data;

namespace Kaira.WebUI.Repositories.ProductRepositories
{
    public class ProductRepository(AppDbContext context) : IProductRepository
    {
        private readonly IDbConnection _db = context.CreateConnection();

        public Task CreateAsync(CreateProductDto productdto)
        {
            string query = "INSERT INTO Products (Name, ImageUrl, Description, Price, CategoryId) " +
                           "VALUES (@Name, @ImageUrl, @Description, @Price, @CategoryId)";
            var parameters = new DynamicParameters(productdto);
            return _db.ExecuteAsync(query, parameters);
        }

        public async Task DeleteAsync(int id)
        {
            string query = "DELETE FROM Products WHERE ProductId = @ProductId";
            var parameters = new DynamicParameters();
            parameters.Add("ProductId", id);
            await _db.ExecuteAsync(query, parameters);


        }

        public async Task<IEnumerable<ResultProductDto>> GetAllAsync()
        {
            string query = @"SELECT p.ProductId, p.Name,p.Description, p.Price,p.ImageUrl,p.CategoryId,c.Name AS CategoryName
    FROM Products p
    INNER JOIN Categories c ON c.CategoryId = p.CategoryId";

            return await _db.QueryAsync<ResultProductDto>(query);
        }


        public async Task<UpdateProductDto> GetByIdAsync(int id)
        {
            string query = "SELECT * FROM Products WHERE ProductId = @ProductId";
            var parameters = new DynamicParameters();
            parameters.Add("ProductId", id);
            return await _db.QueryFirstOrDefaultAsync<UpdateProductDto>(query, parameters);
        }

        public async Task<List<ResultProductDto>> GetLastAddedProductsAsync(int take)
        {
            string query = "SELECT TOP (@Take) *FROM Products ORDER BY CreatedDate DESC";
            var values = await _db.QueryAsync<ResultProductDto>(query, new { Take = take });
            return values.ToList();
        }


        public Task UpdateAsync(UpdateProductDto productdto)
        {
            string query = "UPDATE Products SET Name = @Name, ImageUrl = @ImageUrl, Description = @Description, " +
                           "Price = @Price, CategoryId = @CategoryId WHERE ProductId = @ProductId";
            var parameters = new DynamicParameters(productdto);
            return _db.ExecuteAsync(query, parameters);

        }
    }
}
