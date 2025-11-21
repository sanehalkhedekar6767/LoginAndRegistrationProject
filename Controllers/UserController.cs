using LoginAndRegistrationProject.Filters;
using LoginAndRegistrationProject.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoginAndRegistrationProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        public readonly MyDBContext dbContext;

        public UserController(MyDBContext dbContext)
        {
            this.dbContext = dbContext;
        }
       
        [HttpPost]
        [Route("Registeration")]
        public IActionResult Registeration(UserDTO userDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var user = dbContext.Users.FirstOrDefault(x => x.Email == userDTO.Email);
            if (user == null)
            {
                dbContext.Users.Add(new Models.User
                {
                    FirstName = userDTO.FirstName,
                    LastName = userDTO.LastName,
                    Email = userDTO.Email,
                    Password = userDTO.Password,
                    IsActive = 1,
                    CreatedOn = DateTime.Now
                });


                dbContext.SaveChanges();
                return Ok("User registered successfully");
            }
            else
            {
                return BadRequest("User already exists with this email");
            }
        }
        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginDTO loginDTO)
        {
            var user = dbContext.Users.FirstOrDefault(x => x.Email == loginDTO.Email && x.Password == loginDTO.Password);
            if (user != null)
            {
                return Ok(user);
            }
            return NoContent();
        }

        [HttpGet]
        [Route("GetUsers")]
        //[ActionFilter]
        public IActionResult GetUsers()
        {
            return Ok(dbContext.Users.ToList());
        }
        [HttpGet]
        [Route("GetUserById/{id}")]
        public IActionResult GetUserById(int id)
        {
            var user = dbContext.Users.FirstOrDefault(x => x.UserId == id);
            if (user != null)
            {
                //return Forbid();
                //return Unauthorized();
                return Ok(user);
            }
            return Ok();
            return NotFound("User not found");
        }

        [HttpGet]
        [Route("GetActionFilter")]
        public IActionResult GetActionFilter()
        {
            return Ok(dbContext.Users.ToList());
        }

        [HttpGet]
        [Route("GetExceptionFilter")]
        [CalculatorExceptionFilter]
        public IActionResult GetExceptionFilter(int a, int b)
        {
            int result = a / b;
            return Ok(result);
        }

        [HttpGet]
        [Route("GetResultFilter")]
        [ResultFilterExample]
        public IActionResult GetResultFilter()
        {
            var result = new { FirstName = "Sanehal", LastName = "Khedekar" };
            return Ok();
        }
    }
}
