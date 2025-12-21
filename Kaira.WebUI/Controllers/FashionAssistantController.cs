using Microsoft.AspNetCore.Mvc;

public class FashionAssistantController : Controller
{
    private readonly GeminiFashionService _fashionService;

    public FashionAssistantController(GeminiFashionService fashionService)
    {
        _fashionService = fashionService;
    }

    [HttpPost]
    public async Task<IActionResult> Ask(string userPrompt)
    {
        var result = await _fashionService.GetFashionAdviceAsync(userPrompt);
        return Content(result);
    }

}
