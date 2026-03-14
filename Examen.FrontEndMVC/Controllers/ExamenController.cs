using Examen.Application.DTOs;
using Examen.Application.Interfaces;
using Examen.FrontEndMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Examen.FrontEndMVC.Controllers;

public class ExamenController : Controller
{
    private readonly IExamenService _efService;
    private readonly IExamenService _spService;

    public ExamenController(
        [FromKeyedServices("EF")] IExamenService efService,
        [FromKeyedServices("SP")] IExamenService spService)
    {
        _efService = efService;
        _spService = spService;
    }

    private IExamenService GetService(string metodo) =>
        metodo?.ToUpper() == "SP" ? _spService : _efService;

    public async Task<IActionResult> Index(string metodo = "EF", string? mensaje = null, bool? exito = null)
    {
        var examenes = Enumerable.Empty<ExamenDto>();

        try
        {
            examenes = await GetService(metodo).ConsultarExamen();
        }
        catch (Exception ex)
        {
            mensaje = $"Error al consultar: {ex.Message}";
            exito = false;
        }

        var viewModel = new ExamenIndexViewModel
        {
            Examenes = examenes,
            MetodoActual = metodo,
            Mensaje = mensaje,
            Exito = exito
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Agregar(ExamenFormModel form)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index), new
            {
                metodo = form.Metodo,
                mensaje = "El campo Nombre es obligatorio.",
                exito = false
            });
        }

        try
        {
            var dto = new ExamenDto
            {
                Nombre = form.Nombre,
                Descripcion = form.Descripcion
            };

            var result = await GetService(form.Metodo).AgregarExamen(dto);

            return RedirectToAction(nameof(Index), new
            {
                metodo = form.Metodo,
                mensaje = result.DescripcionRetorno,
                exito = result.CodigoRetorno == 0
            });
        }
        catch (Exception ex)
        {
            return RedirectToAction(nameof(Index), new
            {
                metodo = form.Metodo,
                mensaje = $"Error: {ex.Message}",
                exito = false
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Actualizar(ExamenFormModel form)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction(nameof(Index), new
            {
                metodo = form.Metodo,
                mensaje = "El campo Nombre es obligatorio.",
                exito = false
            });
        }

        try
        {
            var dto = new ExamenDto
            {
                IdExamen = form.IdExamen,
                Nombre = form.Nombre,
                Descripcion = form.Descripcion
            };

            var result = await GetService(form.Metodo).ActualizarExamen(dto);

            return RedirectToAction(nameof(Index), new
            {
                metodo = form.Metodo,
                mensaje = result.DescripcionRetorno,
                exito = result.CodigoRetorno == 0
            });
        }
        catch (Exception ex)
        {
            return RedirectToAction(nameof(Index), new
            {
                metodo = form.Metodo,
                mensaje = $"Error: {ex.Message}",
                exito = false
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Eliminar(int id, string metodo = "EF")
    {
        try
        {
            var result = await GetService(metodo).EliminarExamen(id);

            return RedirectToAction(nameof(Index), new
            {
                metodo,
                mensaje = result.DescripcionRetorno,
                exito = result.CodigoRetorno == 0
            });
        }
        catch (Exception ex)
        {
            return RedirectToAction(nameof(Index), new
            {
                metodo,
                mensaje = $"Error: {ex.Message}",
                exito = false
            });
        }
    }
}
