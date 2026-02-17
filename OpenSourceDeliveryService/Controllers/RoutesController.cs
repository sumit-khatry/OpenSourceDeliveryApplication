using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OpenSourceDeliveryService.Model.ResponseModel;

namespace OpenSourceDeliveryService.Controllers

{
    public class RoutesController : BaseApiController
    {
        //public Routesontroller()
        //{
        //}


        [AllowAnonymous]
        [HttpGet("GetRoutes")]

        public async Task<ActionResult> getAllRoutes(RoutesResponseModel model)
        {

            var data= new List<RoutesResponseModel>();
            return Ok(data);
        }

    }
}
