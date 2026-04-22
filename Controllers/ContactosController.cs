using integradora.Models;
using integradora.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace integradora.Controllers
{
  [Authorize]
  [ApiController]
  [Route("api/contacto")]
  public class ContactosController : ControllerBase
  {
    private readonly ContactoService _contactoService;

    public ContactosController(ContactoService contactoService)
    {
      _contactoService = contactoService;
    }

    [HttpGet("{id}")]
    public ActionResult<Contacto> ObtenerPorId(int id)
    {
      var contacto = _contactoService.ObtenerPorId(id);

      if (contacto == null)
      {
        return NotFound();
      }

      return Ok(contacto);
    }

    [HttpPost("add")]
    public ActionResult<Contacto> Agregar([FromBody] Contacto contacto)
    {
      var nuevoContacto = _contactoService.Crear(contacto);

      return CreatedAtAction(nameof(ObtenerPorId), new { id = nuevoContacto.Id }, nuevoContacto);
    }

    [HttpPut("edit/{id}")]
    public ActionResult Editar(int id, [FromBody] Contacto contacto)
    {
      var editado = _contactoService.Editar(id, contacto);

      if (!editado)
      {
        return NotFound();
      }

      return NoContent();
    }
  }
}