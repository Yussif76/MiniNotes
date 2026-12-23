//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace MiniNotes.Api.Controllers
//{
//    [Authorize(Roles ="Admin")]
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AdminController : ControllerBase
//    {
//        [HttpGet("dashboard")]
//        public IActionResult dashboard()
//        {
//            return Ok(new
//            {
//                message = "welcome Admin",
//                access = "Granted"
//            });
//        }
//    }
//}
