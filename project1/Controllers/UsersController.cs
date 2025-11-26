using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Specialized;
using System.Text.Json;
using UserModel;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace project1.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserServices _userServices;
        
        public UsersController(IUserServices userServices)
        {
            _userServices = userServices;
        }

        //GET: api/<users>
        [HttpGet]
        public IEnumerable<User> Get()
        {
            return _userServices.GetUsers();
        }
 

        // GET api/<users>/5
        [HttpGet("{id}")]
        public ActionResult<User> Get(int id)
        {
           User user= _userServices.GetUserById(id);
            if (user!=null)
            {
                return Ok(user);
            }       
          return NotFound();
        }
        // POST api/<users>

        [HttpPost]
        public ActionResult<User> Post([FromBody] User user)
        {

            User res = _userServices.AddNewUser(user);
            if (res!=null)
            {
                return CreatedAtAction(nameof(Get), new { id = user.UserId }, res);
            }
            else
                return BadRequest();
        }

        //POST
        [HttpPost("Login")]
        public ActionResult<User> Login([FromBody] User user)
        {
            User res = _userServices.Login(user);
            if(res!=null)
            {
                return Ok(res);
            }
                 
            return NotFound();
        }



        // PUT api/<users>/5
        [HttpPut("{id}")]
        public ActionResult<User> Put(int id, [FromBody] User value)
        {
            User res = _userServices.UpdateUser(id, value);
            if (res!= null)
            {
                return Ok(res);
            }
            else
                return BadRequest();  
        }

        // DELETE api/<users>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
