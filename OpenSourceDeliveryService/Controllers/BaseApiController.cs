using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace OpenSourceDeliveryService.Controllers
{
    [ApiVersion("1")]
    [Authorize]
    [Route("/controllers")]
    [ApiController]
    public class BaseApiController : ControllerBase 
    {
      
    }
}
