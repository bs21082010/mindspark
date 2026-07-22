using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MindSpark.Api.Controllers;

[ApiController]
[Route("api/dictionary")]
[Authorize]
public class DictionaryController : ControllerBase
{
    private static readonly HttpClient _http = new();

    [HttpGet("{word}")]
    public async Task<IActionResult> Lookup(string word)
    {
        var url = $"https://api.dictionaryapi.dev/api/v2/entries/en/{Uri.EscapeDataString(word)}";
        var response = await _http.GetAsync(url);
        if (!response.IsSuccessStatusCode)
            return NotFound("Word not found");
        var data = await response.Content.ReadAsStringAsync();
        return Content(data, "application/json");
    }
}
