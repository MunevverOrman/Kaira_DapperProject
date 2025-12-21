namespace Kaira.WebUI.DTOs.CollectionDtos
{
    public class CreateCollectionDto
    {
        public string ImageUrl { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string? ButtonText { get; set; }
        public string? ButtonUrl { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
