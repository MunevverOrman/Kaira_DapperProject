using Dapper;
using Kaira.WebUI.Context;
using Kaira.WebUI.DTOs.CategoryDtos;
using Kaira.WebUI.DTOs.CollectionDtos;
using System.Data;

namespace Kaira.WebUI.Repositories.CollectionRepositories
{
    public class CollectionRepository(AppDbContext context) : ICollectionRepository
    {
        private readonly IDbConnection _db= context.CreateConnection();

        public async Task CreateAsync(CreateCollectionDto collectionDto)
        {
           string query="Insert into Collections(ImageUrl,Title,Description) Values (@ImageUrl,@Title,@Description)";
            var parameters=new DynamicParameters(collectionDto);
            await _db.ExecuteAsync(query,parameters);
        }

        public async Task DeleteAsync(int id)
        {
            string query = "Delete from Collections where CollectionId=@CollectionId";
            var parameters=new DynamicParameters();
            parameters.Add("CollectionId",id);
            await _db.ExecuteAsync(query,parameters);
        }

        public async Task<IEnumerable<ResultCollectionDto>> GetAllAsync()
        {
            string query="Select*from Collections";
            return await _db.QueryAsync<ResultCollectionDto>(query);
        }

        public async Task<UpdateCollectionDto> GetByIdAsync(int id)
        {
            string query="Select*from Collections where CollectionId=@CollectionId";
            var parameters=new DynamicParameters();
            parameters.Add("CollectionId",id);
            return await _db.QueryFirstOrDefaultAsync<UpdateCollectionDto>(query,parameters);
        }

        public Task UpdateAsync(UpdateCollectionDto collectionDto)
        {
            string query="Update Collections set ImageUrl=@ImageUrl,Title=@Title,Description=@Description where CollectionId=@CollectionId";
            var parameters=new DynamicParameters(collectionDto);
            return _db.ExecuteAsync(query,parameters);

        }
        public async Task<ResultCollectionDto?> GetActiveAsync()
        {
            string query = @"
                SELECT TOP 1 CollectionId, Title, Description, ImageUrl, ButtonText, ButtonUrl, IsActive
                FROM Collections
                WHERE IsActive = 1
                ORDER BY CreatedDate DESC";

            return await _db.QueryFirstOrDefaultAsync<ResultCollectionDto>(query);
        }


    }
}
