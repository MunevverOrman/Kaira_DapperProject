using Dapper;
using Kaira.WebUI.Context;
using Kaira.WebUI.DTOs.VideoDtos;
using System.Data;

namespace Kaira.WebUI.Repositories.VideoRepositories
{
    public class VideoRepository(AppDbContext context) : IVideoRepository
    {

        private readonly IDbConnection _db = context.CreateConnection();

        public async Task CreateAsync(CreateVideoDto videoDto)
        {
            string query = "Insert into Videos(Url,BackgroundImageUrl) Values (@Url,@BackgroundImageUrl)";
            var parameters = new DynamicParameters(videoDto);
            await _db.ExecuteAsync(query, parameters);

        }

        public async Task DeleteAsync(int id)
        {
           string query = "Delete from Videos where VideoId=@VideoId";
              var parameters=new DynamicParameters();
                parameters.Add("VideoId",id);
                await _db.ExecuteAsync(query,parameters);
        }

        public async Task<IEnumerable<ResultVideoDto>> GetAllAsync()
        {
            string query = "Select*from Videos";
            return await _db.QueryAsync<ResultVideoDto>(query);
        }

        public async Task<UpdateVideoDto> GetByIdAsync(int id)
        {
            string query = "Select*from Videos where VideoId=@VideoId";
            var parameters = new DynamicParameters();
            parameters.Add("VideoId", id);
            return await _db.QueryFirstOrDefaultAsync<UpdateVideoDto>(query, parameters);

        }

        public async Task<ResultVideoDto> GetFirstAsync()
        {
            string query = "SELECT TOP 1 * FROM Videos ORDER BY VideoId DESC";
            return await _db.QueryFirstOrDefaultAsync<ResultVideoDto>(query);
        }


        public async Task UpdateAsync(UpdateVideoDto videoDto)
        {
            string query = "Update Videos set Url=@Url,BackgroundImageUrl=@BackgroundImageUrl where VideoId=@VideoId";
            var parameters = new DynamicParameters(videoDto);
           await _db.ExecuteAsync(query, parameters);
        }
    }
}
