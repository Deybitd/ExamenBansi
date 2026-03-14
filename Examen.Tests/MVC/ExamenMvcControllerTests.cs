using Examen.Application.DTOs;
using Examen.Application.Interfaces;
using Examen.FrontEndMVC.Controllers;
using Examen.FrontEndMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace Examen.Tests.MVC;

public class ExamenMvcControllerTests
{
    private readonly Mock<IExamenService> _mockEfService;
    private readonly Mock<IExamenService> _mockSpService;
    private readonly ExamenController _controller;

    public ExamenMvcControllerTests()
    {
        _mockEfService = new Mock<IExamenService>();
        _mockSpService = new Mock<IExamenService>();

        var services = new ServiceCollection();
        services.AddKeyedSingleton<IExamenService>("EF", _mockEfService.Object);
        services.AddKeyedSingleton<IExamenService>("SP", _mockSpService.Object);
        var provider = services.BuildServiceProvider();

        _controller = new ExamenController(
            provider.GetRequiredKeyedService<IExamenService>("EF"),
            provider.GetRequiredKeyedService<IExamenService>("SP"));
    }

    [Fact]
    public async Task Index_MetodoEF_UsaServicioEF()
    {
        var examenes = new List<ExamenDto>
        {
            new() { IdExamen = 1, Nombre = "Test EF", Descripcion = "Via EF" }
        };
        _mockEfService.Setup(s => s.ConsultarExamen()).ReturnsAsync(examenes);

        var result = await _controller.Index("EF");

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ExamenIndexViewModel>(viewResult.Model);
        Assert.Single(model.Examenes);
        Assert.Equal("EF", model.MetodoActual);
        _mockEfService.Verify(s => s.ConsultarExamen(), Times.Once);
        _mockSpService.Verify(s => s.ConsultarExamen(), Times.Never);
    }

    [Fact]
    public async Task Index_MetodoSP_UsaServicioSP()
    {
        var examenes = new List<ExamenDto>
        {
            new() { IdExamen = 1, Nombre = "Test SP", Descripcion = "Via SP" }
        };
        _mockSpService.Setup(s => s.ConsultarExamen()).ReturnsAsync(examenes);

        var result = await _controller.Index("SP");

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ExamenIndexViewModel>(viewResult.Model);
        Assert.Equal("SP", model.MetodoActual);
        _mockSpService.Verify(s => s.ConsultarExamen(), Times.Once);
        _mockEfService.Verify(s => s.ConsultarExamen(), Times.Never);
    }

    [Fact]
    public async Task Index_ErrorEnServicio_MuestraMensajeError()
    {
        _mockEfService.Setup(s => s.ConsultarExamen()).ThrowsAsync(new Exception("Conexión fallida"));

        var result = await _controller.Index("EF");

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ExamenIndexViewModel>(viewResult.Model);
        Assert.False(model.Exito);
        Assert.Contains("Conexión fallida", model.Mensaje);
    }

    [Fact]
    public async Task Index_MetodoDefault_UsaEF()
    {
        _mockEfService.Setup(s => s.ConsultarExamen()).ReturnsAsync(new List<ExamenDto>());

        await _controller.Index();

        _mockEfService.Verify(s => s.ConsultarExamen(), Times.Once);
        _mockSpService.Verify(s => s.ConsultarExamen(), Times.Never);
    }

    [Fact]
    public async Task Agregar_DatosValidos_RedirigeConExito()
    {
        var spResponse = new OperationResponseDto { CodigoRetorno = 0, DescripcionRetorno = "Agregado" };
        _mockEfService.Setup(s => s.AgregarExamen(It.IsAny<ExamenDto>())).ReturnsAsync(spResponse);

        var form = new ExamenFormModel { Nombre = "Nuevo Examen", Descripcion = "Desc", Metodo = "EF" };
        var result = await _controller.Agregar(form);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal(true, redirect.RouteValues!["exito"]);
    }

    [Fact]
    public async Task Agregar_ModelInvalido_RedirigeConError()
    {
        _controller.ModelState.AddModelError("Nombre", "Requerido");

        var form = new ExamenFormModel { Nombre = "", Descripcion = "Desc", Metodo = "EF" };
        var result = await _controller.Agregar(form);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(false, redirect.RouteValues!["exito"]);
    }

    [Fact]
    public async Task Actualizar_DatosValidos_RedirigeConExito()
    {
        var spResponse = new OperationResponseDto { CodigoRetorno = 0, DescripcionRetorno = "Actualizado" };
        _mockSpService.Setup(s => s.ActualizarExamen(It.IsAny<ExamenDto>())).ReturnsAsync(spResponse);

        var form = new ExamenFormModel { IdExamen = 1, Nombre = "Edit", Descripcion = "D", Metodo = "SP" };
        var result = await _controller.Actualizar(form);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("SP", redirect.RouteValues!["metodo"]);
    }

    [Fact]
    public async Task Eliminar_IdValido_RedirigeConResultado()
    {
        var spResponse = new OperationResponseDto { CodigoRetorno = 0, DescripcionRetorno = "Eliminado" };
        _mockEfService.Setup(s => s.EliminarExamen(3)).ReturnsAsync(spResponse);

        var result = await _controller.Eliminar(3, "EF");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal(true, redirect.RouteValues!["exito"]);
    }

    [Fact]
    public async Task Eliminar_ErrorEnServicio_RedirigeConMensajeError()
    {
        _mockEfService.Setup(s => s.EliminarExamen(It.IsAny<int>()))
            .ThrowsAsync(new Exception("Error de BD"));

        var result = await _controller.Eliminar(1, "EF");

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(false, redirect.RouteValues!["exito"]);
        Assert.Contains("Error", redirect.RouteValues["mensaje"]!.ToString());
    }
}
