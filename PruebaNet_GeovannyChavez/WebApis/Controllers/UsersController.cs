using Aplicacion.Interfaces.UseCase;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Transversal.coman;
using WebApis.Helpers;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApis.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly IUserUseCase _userUseCase;
        private readonly AppSetting _appSetting;
        // GET: api/<UsersController>
        public UsersController(IUserUseCase userUseCase, IOptions<AppSetting> appSetting)
        {
            _userUseCase = userUseCase;
            _appSetting = appSetting.Value;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var crear = await _userUseCase.GetAll();

            if (crear.IsSuccess)
            {
                return Ok(crear);
            }
            return BadRequest(crear);
        }

        // GET api/<UsersController>/5
        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var crear = await _userUseCase.Get(id);
           
            if (crear.IsSuccess)
            {
               return Ok(crear);
            }
            return BadRequest(crear);
        }
        [AllowAnonymous]
        [HttpPost("Auth")]
        public async Task<IActionResult> Auth([FromBody] Users userDTO)
        {
            var crear = await _userUseCase.Auth(userDTO.Email,userDTO.PasswordHash);

            if (crear.IsSuccess)
            {
                var tocken = BuildToken(crear);
                crear.Data.PasswordHash = tocken;
                return Ok(crear);
            }
            return BadRequest(crear);
        }

        // POST api/<UsersController>
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Users value)
        {
            var use = await _userUseCase.Create(value);
            if (use.IsSuccess)
            {
                return Ok(use);
            }
            return BadRequest(use);
        }

        // PUT api/<UsersController>/5
        [HttpPut()]
        public async Task<IActionResult> Put( [FromBody] Users value)
        {
            var use = await _userUseCase.Update(value);
            if (use.IsSuccess) { return Ok(use); }
            return BadRequest(use);
        }

        // DELETE api/<UsersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
        private string BuildToken(Response<Users> response)
        {
            var tockenHealder = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_appSetting.Secret);
            var tokenDescription = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, response.Data.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(6),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256),
                Issuer = _appSetting.Issuer,
                Audience = _appSetting.Audience,
            };
            var token = tockenHealder.CreateToken(tokenDescription);
            var tockenString = tockenHealder.WriteToken(token);
            return tockenString;
        }
    }
}
