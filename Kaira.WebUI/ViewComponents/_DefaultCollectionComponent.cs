using Kaira.WebUI.Repositories.CollectionRepositories;
using Microsoft.AspNetCore.Mvc;

namespace Kaira.WebUI.ViewComponents.Default
{
    public class _DefaultCollectionComponent(ICollectionRepository collectionRepository) : ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await collectionRepository.GetActiveAsync();
            return View(value);
        }
    }
}
