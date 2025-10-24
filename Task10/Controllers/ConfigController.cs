using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Task10.Models;

namespace Task10.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly MySettings _mySettings;

        public ConfigController(IConfiguration configuration, IOptions<MySettings> options)
        {
            _configuration = configuration;
            _mySettings = options.Value;
        }

        [HttpGet]
        public IActionResult GetConfig()
        {
            // Read manually
            var manual = new
            {
                ApplicationName = _configuration["MySettings:ApplicationName"],
                Version = _configuration["MySettings:Version"],
                MaxItems = int.Parse(_configuration["MySettings:MaxItems"])
            };

            // Read using Options pattern
            var optionsPattern = new
            {
                ApplicationName = _mySettings.ApplicationName,
                Version = _mySettings.Version,
                MaxItems = _mySettings.MaxItems
            };

            return Ok(new
            {
                ManualRead = manual,
                OptionsPattern = optionsPattern
            });
        }
    }
}
