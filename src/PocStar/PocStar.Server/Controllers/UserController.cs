using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using PocStar.Application.Dto;
using PocStar.Application.Interfaces;
using System.Net;

namespace PocStar.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UserController : Controller
    {
        private readonly IUserServices _services;

        public UserController(IUserServices services)
        {
            _services = services;
        }

        /// <summary>
        /// Login Route
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login([FromBody] UserLoginDTO model)
        {
            try
            {
                var loginApp = await _services.LoginUser(model);
                if (loginApp == null) return BadRequest("User is invalid");

                return Ok(loginApp);

            }
            catch (Exception ex)
            {
                return Problem(detail: ex.Message, title: "An unexpected error occurred. Try again later!");
            }
        }

        /// <summary>
        /// Create new User
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserDTO model)
        {
            try
            {
                var newUser = await _services.ProcessAndSaveUser(model);

                if(newUser.Item2 is false) return BadRequest("Nao foi possível criar o usuario no momento");

                return Ok(newUser.Item1);

            }
            catch (Exception ex)
            {
                return Problem(detail: ex.Message, title: "An unexpected error occurred. Try again later!");
            }
        }

    }
}
