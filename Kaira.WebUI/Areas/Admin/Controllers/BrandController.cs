using Kaira.WebUI.DTOs.BrandDtos;
using Kaira.WebUI.Repositories.BrandRepositories;
using Microsoft.AspNetCore.Mvc;

namespace Kaira.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class BrandController(IBrandRepository _brandRepository) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var values = await _brandRepository.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateBrand() => View();

        [HttpPost]
        public async Task<IActionResult> CreateBrand(CreateBrandDto dto)
        {
            await _brandRepository.CreateAsync(dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateBrand(int id)
        {
            var value = await _brandRepository.GetByIdAsync(id);
            if (value is null) return NotFound();
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateBrand(UpdateBrandDto dto)
        {
            await _brandRepository.UpdateAsync(dto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteBrand(int id)
        {
            await _brandRepository.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
