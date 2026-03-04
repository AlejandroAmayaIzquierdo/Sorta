using Microsoft.AspNetCore.Mvc;
using Services;

namespace Controllers;

[ApiController]
[Route("api/[controller]")]
public class ImagesController(ImagesService imagesService) : ControllerBase
{
    private readonly ImagesService _imagesService = imagesService;

    [HttpGet("test")]
    public async Task<IActionResult> Test()
    {
        var image = await _imagesService.DescribeImageAsync(Guid.NewGuid());
        return Ok(image);
    }
    
}