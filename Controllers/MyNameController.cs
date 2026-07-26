using Microsoft.AspNetCore.Mvc;

namespace VersionControlGit.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MyNameController : ControllerBase
    {

        private readonly ILogger<MyNameController> _logger;

        public MyNameController(ILogger<MyNameController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var PersonName = new MyName { PersonName = "Valentine Miller"};
            return Ok(PersonName);
        }

    }
}