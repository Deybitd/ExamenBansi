using Examen.Application.DTOs;
using Examen.Application.Services;
using Examen.Domain.Entities;
using Examen.Domain.Interfaces;
using Examen.Domain.Models;
using Moq;

namespace Examen.Tests.Application;

public class ExamenServiceTests
{
    private readonly Mock<IExamenRepository> _mockRepo;
    private readonly ExamenService _service;

    public ExamenServiceTests()
    {
        _mockRepo = new Mock<IExamenRepository>();
        _service = new ExamenService(_mockRepo.Object);
    }

    [Fact]
    public async Task ConsultarExamen_RetornaListaMapeada()
    {
        var entities = new List<ExamenEntity>
        {
            new() { IdExamen = 1, Nombre = "Matemáticas", Descripcion = "Examen de álgebra" },
            new() { IdExamen = 2, Nombre = "Ciencias", Descripcion = "Examen de biología" }
        };
        _mockRepo.Setup(r => r.ConsultarExamen()).ReturnsAsync(entities);

        var result = (await _service.ConsultarExamen()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal("Matemáticas", result[0].Nombre);
        Assert.Equal("Examen de biología", result[1].Descripcion);
        _mockRepo.Verify(r => r.ConsultarExamen(), Times.Once);
    }

    [Fact]
    public async Task ConsultarExamen_ListaVacia_RetornaVacio()
    {
        _mockRepo.Setup(r => r.ConsultarExamen()).ReturnsAsync(new List<ExamenEntity>());

        var result = await _service.ConsultarExamen();

        Assert.Empty(result);
    }

    [Fact]
    public async Task AgregarExamen_DelegaAlRepositorio_YMapeaRespuesta()
    {
        var dto = new ExamenDto { Nombre = "Historia", Descripcion = "Examen parcial" };
        var spResponse = new OperationResponse { CodigoRetorno = 0, DescripcionRetorno = "Examen agregado exitosamente" };

        _mockRepo.Setup(r => r.AgregarExamen(It.Is<ExamenEntity>(
            e => e.Nombre == "Historia" && e.Descripcion == "Examen parcial"
        ))).ReturnsAsync(spResponse);

        var result = await _service.AgregarExamen(dto);

        Assert.Equal(0, result.CodigoRetorno);
        Assert.Equal("Examen agregado exitosamente", result.DescripcionRetorno);
    }

    [Fact]
    public async Task ActualizarExamen_EnviaIdYDatos_Correctamente()
    {
        var dto = new ExamenDto { IdExamen = 5, Nombre = "Física", Descripcion = "Actualizado" };
        var spResponse = new OperationResponse { CodigoRetorno = 0, DescripcionRetorno = "Examen actualizado exitosamente" };

        _mockRepo.Setup(r => r.ActualizarExamen(It.Is<ExamenEntity>(
            e => e.IdExamen == 5 && e.Nombre == "Física"
        ))).ReturnsAsync(spResponse);

        var result = await _service.ActualizarExamen(dto);

        Assert.Equal(0, result.CodigoRetorno);
    }

    [Fact]
    public async Task EliminarExamen_DelegaConIdCorrecto()
    {
        var spResponse = new OperationResponse { CodigoRetorno = 0, DescripcionRetorno = "Examen eliminado exitosamente" };
        _mockRepo.Setup(r => r.EliminarExamen(10)).ReturnsAsync(spResponse);

        var result = await _service.EliminarExamen(10);

        Assert.Equal(0, result.CodigoRetorno);
        _mockRepo.Verify(r => r.EliminarExamen(10), Times.Once);
    }

    [Fact]
    public async Task AgregarExamen_ErrorEnRepo_PropagaCodigoError()
    {
        var dto = new ExamenDto { Nombre = "Test", Descripcion = "Desc" };
        var spResponse = new OperationResponse { CodigoRetorno = -1, DescripcionRetorno = "Error de BD" };

        _mockRepo.Setup(r => r.AgregarExamen(It.IsAny<ExamenEntity>())).ReturnsAsync(spResponse);

        var result = await _service.AgregarExamen(dto);

        Assert.Equal(-1, result.CodigoRetorno);
        Assert.Equal("Error de BD", result.DescripcionRetorno);
    }
}
