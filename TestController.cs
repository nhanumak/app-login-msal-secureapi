using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace SecureApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [Authorize]
    [HttpGet]
    public IActionResult Get()
    {
        var result = new HttpResponseMessage() { StatusCode=System.Net.HttpStatusCode.OK, 
            Content= new StringContent("{\"status\":\"checked\"}", Encoding.UTF8, "application/json")
        };
        return Ok(result);
    }
}