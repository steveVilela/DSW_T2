using Microsoft.AspNetCore.Mvc;
using DSW1_T2_LEZAMA_VILELA_SLY.Data;
using DSW1_T2_LEZAMA_VILELA_SLY.Models;

namespace DSW1_T2_LEZAMA_VILELA_SLY.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PasajesApiController : ControllerBase
{
    private readonly PasajesRepositorio _repo;

    public PasajesApiController(PasajesRepositorio repo)
    {
        _repo = repo;
    }

    [HttpGet("GetPasajes")]
    public IActionResult GetPasajes()
    {
        return Ok(_repo.ListarPasajes());
    }

    [HttpGet("GetPasajeros")]
    public IActionResult GetPasajeros()
    {
        return Ok(_repo.ListarPasajeros());
    }

    [HttpGet("GetPasajePorId/{id}")]
    public IActionResult GetPasajePorId(int id)
    {
        var pasaje = _repo.ObtenerPasaje(id);
        if (pasaje == null) return NotFound($"No existe el pasaje {id}");
        return Ok(pasaje);
    }

    [HttpPut("ActualizarPasaje")]
    public IActionResult ActualizarPasaje([FromBody] Pasaje pasaje)
    {
        string mensaje = _repo.ActualizarPasaje(pasaje);
        return Ok(mensaje);
    }
}