using CRUD_gigx.Models;
using CRUD_gigx.Services;
using Microsoft.AspNetCore.Mvc;

namespace CRUD_gigx.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonasController : ControllerBase
    {
        private readonly IPersonaService _service;

        public PersonasController(IPersonaService service)
        {
            _service = service;
        }

        [HttpGet("GetAll")]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("GetbyId{id}")]
        public IActionResult GetById(int id)
        {
            var persona = _service.GetById(id);
            if (persona == null) return NotFound();
            return Ok(persona);
        }

        [HttpPost("Create")]
        public IActionResult Create(Persona persona)
        {
            var nueva = _service.Create(persona);
            return CreatedAtAction(nameof(GetById), new { id = nueva.Id }, nueva);
        }

        [HttpPut("Update{id}")]
        public IActionResult Update(int id, Persona persona)
        {
            var actualizada = _service.Update(id, persona);
            if (actualizada == null) return NotFound();
            return Ok(actualizada);
        }

        [HttpDelete("Delete{id}")]
        public IActionResult Delete(int id)
        {
            var eliminado = _service.Delete(id);
            if (!eliminado) return NotFound();
            return NoContent();
        }
    }

}
