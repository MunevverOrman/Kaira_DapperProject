using Kaira.WebUI.Repositories;
using Kaira.WebUI.Repositories.TestimonialRepositories;
using Microsoft.AspNetCore.Mvc;

namespace Kaira.WebUI.ViewComponents
{
    public class _DefaultTestimonialsComponent(ITestimonialRepository _testimonialRepository):ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _testimonialRepository.GetAllAsync();
            return View(values);
        }
    }
}
