using AgendaAPI.Domain.Dtos;
using AgendaAPI.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgendaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;
        
        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] UsuarioCreateDto dto)
        {
            var (id, mensaje) = await _service.RegistrarAsync(dto);
            if (id is null) return BadRequest(new { mensaje });
            return CreatedAtAction(nameof(GetById), new { id }, new { usuarioId = id, mensaje });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.ObtenerAsync(id);
            if (data is null) return NotFound(new { mensaje = "Usuario no encontrado" });
            return Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> List([FromQuery] string? municipio = null)
        {
            var data = await _service.ListarAsync(municipio);
            return Ok(data);
        }

    }
}
