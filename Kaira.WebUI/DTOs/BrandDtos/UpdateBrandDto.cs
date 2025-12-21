namespace Kaira.WebUI.DTOs.BrandDtos
{
    public class UpdateBrandDto
    {
        public int BrandId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? LogoUrl { get; set; }
        public string? WebsiteUrl { get; set; }
        public bool IsActive { get; set; }
    }
}
