using Examen.API.Controllers;
using Examen.Application.DTOs;
using Examen.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Examen.Tests.API;

public class ExamenApiControllerTests
{
    private readonly Mock<IExamenService> _mockService;
    private readonly ExamenController _controller;

    public ExamenApiControllerTests()
    {
        _mockService = new Mock<IExamenService>();
        _controller = new ExamenController(_mockService.Object);
    }

    [Fact]
    public async Task ConsultarExamen_RetornaOkConLista()
    {
        var examenes = new List<ExamenDto>
        {
            new() { IdExamen = 1, Nombre = "Test", Descripcion = "Desc" }
        };
        _mockService.Setup(s => s.ConsultarExamen()).ReturnsAsync(examenes);

        var result = await _controller.ConsultarExamen();

        var okResult = Assert.IsType<OkObjectResult>(result);
        var data = Assert.IsAssignableFrom<IEnumerable<ExamenDto>>(okResult.Value);
        Assert.Single(data);
    }

    [Fact]
    public async Task AgregarExamen_NombreVacio_RetornaBadRequest()
    {
        var dto = new ExamenDto { Nombre = "", Descripcion = "Desc" };

        var result = await _controller.AgregarExamen(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<OperationResponseDto>(badRequest.Value);
        Assert.Equal(-1, response.CodigoRetorno);
    }

    [Fact]
    public async Task AgregarExamen_NombreValido_RetornaOk()
    {
        var dto = new ExamenDto { Nombre = "Válido", Descripcion = "Desc" };
        var spResponse = new OperationResponseDto { CodigoRetorno = 0, DescripcionRetorno = "OK" };
        _mockService.Setup(s => s.AgregarExamen(dto)).ReturnsAsync(spResponse);

        var result = await _controller.AgregarExamen(dto);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<OperationResponseDto>(okResult.Value);
        Assert.Equal(0, response.CodigoRetorno);
    }

    [Fact]
    public async Task ActualizarExamen_IdInvalido_RetornaBadRequest()
    {
        var dto = new ExamenDto { IdExamen = 0, Nombre = "Test", Descripcion = "Desc" };

        var result = await _controller.ActualizarExamen(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<OperationResponseDto>(badRequest.Value);
        Assert.Contains("ID", response.DescripcionRetorno);
    }

    [Fact]
    public async Task ActualizarExamen_NombreVacio_RetornaBadRequest()
    {
        var dto = new ExamenDto { IdExamen = 1, Nombre = "  ", Descripcion = "Desc" };

        var result = await _controller.ActualizarExamen(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<OperationResponseDto>(badRequest.Value);
        Assert.Contains("nombre", response.DescripcionRetorno);
    }

    [Fact]
    public async Task ActualizarExamen_DatosValidos_RetornaOk()
    {
        var dto = new ExamenDto { IdExamen = 1, Nombre = "Editado", Descripcion = "Desc" };
        var spResponse = new OperationResponseDto { CodigoRetorno = 0, DescripcionRetorno = "OK" };
        _mockService.Setup(s => s.ActualizarExamen(dto)).ReturnsAsync(spResponse);

        var result = await _controller.ActualizarExamen(dto);

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task EliminarExamen_IdInvalido_RetornaBadRequest()
    {
        var result = await _controller.EliminarExamen(0);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var response = Assert.IsType<OperationResponseDto>(badRequest.Value);
        Assert.Equal(-1, response.CodigoRetorno);
    }

    [Fact]
    public async Task EliminarExamen_IdValido_RetornaOk()
    {
        var spResponse = new OperationResponseDto { CodigoRetorno = 0, DescripcionRetorno = "Eliminado" };
        _mockService.Setup(s => s.EliminarExamen(5)).ReturnsAsync(spResponse);

        var result = await _controller.EliminarExamen(5);

        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<OperationResponseDto>(okResult.Value);
        Assert.Equal(0, response.CodigoRetorno);
    }
}
