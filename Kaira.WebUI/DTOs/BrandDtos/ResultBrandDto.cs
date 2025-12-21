namespace Kaira.WebUI.DTOs.BrandDtos
{
    public class ResultBrandDto
    {
        public int BrandId { get; set; }
        public string? Name { get; set; }
        public string? LogoUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
