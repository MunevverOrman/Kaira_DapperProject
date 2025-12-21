using Dapper;
using Kaira.WebUI.Context;
using Kaira.WebUI.DTOs.BrandDtos;
using System.Data;

namespace Kaira.WebUI.Repositories.BrandRepositories
{
    public class BrandRepository(AppDbContext context) : IBrandRepository
    {
        private readonly IDbConnection _db = context.CreateConnection();

        public async Task<IEnumerable<ResultBrandDto>> GetAllAsync()
        {
            string query = "SELECT * FROM Brands ORDER BY CreatedDate DESC";
            return await _db.QueryAsync<ResultBrandDto>(query);
        }

        public async Task<IEnumerable<ResultBrandDto>> GetAllActiveAsync()
        {
            string query = "SELECT * FROM Brands WHERE IsActive=1 ORDER BY CreatedDate DESC";
            return await _db.QueryAsync<ResultBrandDto>(query);
        }

        public async Task<UpdateBrandDto?> GetByIdAsync(int id)
        {
            string query = "SELECT * FROM Brands WHERE BrandId=@BrandId";
            return await _db.QueryFirstOrDefaultAsync<UpdateBrandDto>(query, new { BrandId = id });
        }

        public async Task CreateAsync(CreateBrandDto dto)
        {
            string query = @"INSERT INTO Brands (Name,LogoUrl,WebsiteUrl,IsActive,CreatedDate)
                             VALUES (@Name,@LogoUrl,@WebsiteUrl,@IsActive,GETDATE())";
            await _db.ExecuteAsync(query, dto);
        }

        public async Task UpdateAsync(UpdateBrandDto dto)
        {
            string query = @"UPDATE Brands SET
                             Name=@Name,
                             LogoUrl=@LogoUrl,
                             WebsiteUrl=@WebsiteUrl,
                             IsActive=@IsActive
                             WHERE BrandId=@BrandId";
            await _db.ExecuteAsync(query, dto);
        }

        public async Task DeleteAsync(int id)
        {
            string query = "DELETE FROM Brands WHERE BrandId=@BrandId";
            await _db.ExecuteAsync(query, new { BrandId = id });
        }
    }
}
