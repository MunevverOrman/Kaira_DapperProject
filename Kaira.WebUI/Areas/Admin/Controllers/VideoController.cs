using Kaira.WebUI.DTOs.VideoDtos;
using Kaira.WebUI.Repositories.VideoRepositories;
using Microsoft.AspNetCore.Mvc;

namespace Kaira.WebUI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class VideoController(IVideoRepository _videoRepository) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var values = await _videoRepository.GetAllAsync();
            return View(values);
        }

        [HttpGet]
        public IActionResult CreateVideo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateVideo(CreateVideoDto dto)
        {
            await _videoRepository.CreateAsync(dto);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> UpdateVideo(int id)
        {
            var value = await _videoRepository.GetByIdAsync(id);
            if (value is null) return NotFound();
            return View(value);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateVideo(UpdateVideoDto dto)
        {
            await _videoRepository.UpdateAsync(dto);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteVideo(int id)
        {
            await _videoRepository.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
