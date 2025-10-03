using Microsoft.AspNetCore.Mvc;
using Aplicacion.Interfaces.UseCase;
using Domain.Entity;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebApis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommerceController : ControllerBase
    {
        private readonly ICommerUseCase _commerUseCase;
        private readonly ICommenerrorUSecas _commererrorUSecas;
        public CommerceController(ICommerUseCase commerUseCase,ICommenerrorUSecas commenerrorUSecas)

        {
            _commerUseCase = commerUseCase;
            _commererrorUSecas = commenerrorUSecas;
        }
        // GET: api/<CommerceController>
        [HttpGet]
        public async Task<IActionResult>  Get()
        {
            var crear = await _commerUseCase.GetAll();
            if (crear.IsSuccess)
            {
                return Ok(crear);
            }
            return BadRequest(crear);


        }
        [HttpGet("quarantine")]
        public async Task<IActionResult> Getall()
        {
            var crear = await _commererrorUSecas.GetAll();
            if (crear.IsSuccess)
            {
                return Ok(crear);
            }
            return BadRequest(crear);


        }

        // GET api/<CommerceController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<CommerceController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Commerce value)
        {
            var crear = await _commerUseCase.Create(value);
            if (crear.IsSuccess)
            {
                return Ok(crear);
            }
            else
            {
                return BadRequest(crear);
            }
        }

        [HttpPost("file")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest();
            }
            try
            {
                using var stream = new StreamReader(file.OpenReadStream());
                var commerces = new List<Commerce>();

                while (!stream.EndOfStream)
                {
                    var line = await stream.ReadLineAsync();
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        // Clean the line by removing unwanted characters like quotes  
                        line = line.Replace("\"", string.Empty);
                        var values = line.Split(',');

                        if (values.Length > 0)
                        {
                            if (!int.TryParse(values[2].ToString(), out _))
                            {
                                values[2] = "0";
                            }
                        }
                        var numero = int.Parse(values[2].ToString());

                        if (!DateTime.TryParseExact(values[4].ToString(), "yyyy-MM-dd HH:mm:ss",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out var fecha))
                        {
                            fecha = DateTime.Now;
                        }

                        var commerce = new Commerce
                        {
                            Nombre = values[0].ToString(),
                            Descripcion = values[1].ToString(),
                            Pc_nomdoc = numero,
                            Pc_nomcomred = values[3].ToString(),
                            Pc_processdate = fecha
                        };
                        commerces.Add(commerce);
                    }
                }

                var crear = await _commerUseCase.CreateAll(commerces);
                if (crear.IsSuccess)
                {
                    return Ok(crear);
                }
                else
                {
                    return BadRequest(crear);
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error al procesar el archivo: {ex.Message}");
            }
        }
        // PUT api/<CommerceController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<CommerceController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
