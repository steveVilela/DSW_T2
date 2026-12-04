using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using DSW1_T2_ClienteMVC.Models;

namespace DSW1_T2_ClienteMVC.Controllers;

public class PasajesController : Controller
{
    private readonly string _urlApi;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public PasajesController(IConfiguration config)
    {
        _urlApi = config["UrlApi"]!;
    }

    // 1. Listado con paginación de 6 registros por página
    public async Task<IActionResult> ListadoPasajes(int p = 1)
    {
        var lista = new List<Pasaje>();
        using (var client = new HttpClient())
        {
            var response = await client.GetAsync(_urlApi + "GetPasajes");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                lista = JsonSerializer.Deserialize<List<Pasaje>>(json, _jsonOptions) ?? new List<Pasaje>();
            }
        }

        int registrosPorPagina = 6;
        int totalRegistros = lista.Count;
        int totalPaginas = (int)Math.Ceiling((double)totalRegistros / registrosPorPagina);

        if (p < 1) p = 1;
        if (totalPaginas > 0 && p > totalPaginas) p = totalPaginas;

        var paginados = lista
            .Skip((p - 1) * registrosPorPagina)
            .Take(registrosPorPagina)
            .ToList();

        ViewBag.TotalRegistros = totalRegistros;
        ViewBag.TotalPaginas = totalPaginas;
        ViewBag.PaginaActual = p;

        return View(paginados);
    }

    // 2a. GET: Consultar Pasaje por ID y cargar ViewBag.Pasajeros
    [HttpGet]
    public async Task<IActionResult> ActualizarPasaje(int id)
    {
        Pasaje pasaje = new();
        List<Pasajero> pasajeros = new();

        using (var client = new HttpClient())
        {
            var respPasaje = await client.GetAsync(_urlApi + $"GetPasajePorId/{id}");
            if (respPasaje.IsSuccessStatusCode)
            {
                var json = await respPasaje.Content.ReadAsStringAsync();
                pasaje = JsonSerializer.Deserialize<Pasaje>(json, _jsonOptions) ?? new Pasaje();
            }

            var respPasajeros = await client.GetAsync(_urlApi + "GetPasajeros");
            if (respPasajeros.IsSuccessStatusCode)
            {
                var json = await respPasajeros.Content.ReadAsStringAsync();
                pasajeros = JsonSerializer.Deserialize<List<Pasajero>>(json, _jsonOptions) ?? new List<Pasajero>();
            }
        }

        ViewBag.Pasajeros = new SelectList(pasajeros, "id_pasajero", "nompasajero", pasaje.id_pasajero);
        return View(pasaje);
    }

    // 2a. POST: Enviar actualización al Web API y mostrar mensaje de confirmación
    [HttpPost]
    public async Task<IActionResult> ActualizarPasaje(Pasaje pasaje)
    {
        List<Pasajero> pasajeros = new();

        using (var client = new HttpClient())
        {
            var contenido = new StringContent(
                JsonSerializer.Serialize(pasaje),
                Encoding.UTF8,
                "application/json");

            var response = await client.PutAsync(_urlApi + "ActualizarPasaje", contenido);
            if (response.IsSuccessStatusCode)
            {
                ViewBag.Mensaje = await response.Content.ReadAsStringAsync();
            }
            else
            {
                ViewBag.Mensaje = "Error al actualizar el pasaje.";
            }

            var respPasajeros = await client.GetAsync(_urlApi + "GetPasajeros");
            if (respPasajeros.IsSuccessStatusCode)
            {
                var json = await respPasajeros.Content.ReadAsStringAsync();
                pasajeros = JsonSerializer.Deserialize<List<Pasajero>>(json, _jsonOptions) ?? new List<Pasajero>();
            }
        }

        ViewBag.Pasajeros = new SelectList(pasajeros, "id_pasajero", "nompasajero", pasaje.id_pasajero);
        return View(pasaje);
    }
}