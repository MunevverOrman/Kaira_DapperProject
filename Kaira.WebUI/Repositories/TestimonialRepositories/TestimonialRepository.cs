using Dapper;
using Kaira.WebUI.Context;
using Kaira.WebUI.DTOs.TestimonialDtos;
using System.Data;

namespace Kaira.WebUI.Repositories.TestimonialRepositories
{
    public class TestimonialRepository(AppDbContext context) : ITestimonialRepository
    {

        private readonly IDbConnection _db = context.CreateConnection();

        public async Task CreateAsync(CreateTestimonialDto testimonialDto)
        {
           string query="Insert into Testimonials(NameSurname,Comment) Values (@NameSurname,@Comment)";
            var parameters=new DynamicParameters(testimonialDto);
            await _db.ExecuteAsync(query,parameters);
        }

        public async Task DeleteAsync(int id)
        {
           string query = "Delete from Testimonials where TestimonialId=@TestimonialId";
              var parameters=new DynamicParameters();
                parameters.Add("TestimonialId",id);
                await _db.ExecuteAsync(query,parameters);
        }

        public async Task<IEnumerable<ResultTestimonialDto>> GetAllAsync()
        {
            string query="Select*from Testimonials";
            return await _db.QueryAsync<ResultTestimonialDto>(query);

        }

        public async Task<UpdateTestimonialDto> GetByIdAsync(int id)
        {
           string query="Select*from Testimonials where TestimonialId=@TestimonialId";
            var parameters=new DynamicParameters();
            parameters.Add("TestimonialId",id);
            return await _db.QueryFirstOrDefaultAsync<UpdateTestimonialDto>(query,parameters);
        }

        public Task UpdateAsync(UpdateTestimonialDto testimonialDto)
        {
            string query="Update Testimonials set NameSurname=@NameSurname,Comment=@Comment where TestimonialId=@TestimonialId";
            var parameters=new DynamicParameters(testimonialDto);
            return _db.ExecuteAsync(query,parameters);

        }
    }
}
