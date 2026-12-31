using Microsoft.AspNetCore.Mvc;

namespace HaS_Server.Controllers;

[ApiController]
[Route("[controller]")]
public class LobbyController : ControllerBase
{
	[HttpGet]
	public IActionResult Get()
	{
		return Ok();
	}

	[HttpPost]
	public IActionResult Post()
	{
		return Ok();
	}
}
