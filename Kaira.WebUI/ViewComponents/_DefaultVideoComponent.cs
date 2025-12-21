
using Kaira.WebUI.Repositories.VideoRepositories;
using Microsoft.AspNetCore.Mvc;

namespace Kaira.WebUI.ViewComponents
{
    public class _DefaultVideoComponent(IVideoRepository _videoRepository): ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var value = await _videoRepository.GetFirstAsync();
            return View(value);
        }
    }
}
