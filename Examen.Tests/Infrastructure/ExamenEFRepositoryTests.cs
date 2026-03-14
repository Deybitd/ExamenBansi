using Examen.Domain.Entities;
using Examen.Infrastructure.Data;
using Examen.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Examen.Tests.Infrastructure;

public class ExamenEFRepositoryTests : IDisposable
{
    private readonly ExamenDbContext _context;
    private readonly ExamenEFRepository _repository;

    public ExamenEFRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ExamenDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new ExamenDbContext(options);
        _repository = new ExamenEFRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    [Fact]
    public async Task ConsultarExamen_SinDatos_RetornaListaVacia()
    {
        var result = await _repository.ConsultarExamen();

        Assert.Empty(result);
    }

    [Fact]
    public async Task ConsultarExamen_ConDatos_RetornaTodos()
    {
        _context.Examenes.AddRange(
            new ExamenEntity { IdExamen = 1, Nombre = "Exam1", Descripcion = "Desc1" },
            new ExamenEntity { IdExamen = 2, Nombre = "Exam2", Descripcion = "Desc2" }
        );
        await _context.SaveChangesAsync();

        var result = (await _repository.ConsultarExamen()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, e => e.Nombre == "Exam1");
        Assert.Contains(result, e => e.Nombre == "Exam2");
    }

    [Fact]
    public async Task AgregarExamen_InsertaCorrectamente()
    {
        var entity = new ExamenEntity { Nombre = "Nuevo", Descripcion = "Descripción" };

        var response = await _repository.AgregarExamen(entity);

        Assert.Equal(0, response.CodigoRetorno);
        Assert.Single(_context.Examenes);
        Assert.Equal("Nuevo", _context.Examenes.First().Nombre);
    }

    [Fact]
    public async Task ActualizarExamen_Existente_ActualizaDatos()
    {
        _context.Examenes.Add(new ExamenEntity { IdExamen = 1, Nombre = "Original", Descripcion = "Desc" });
        await _context.SaveChangesAsync();

        var updated = new ExamenEntity { IdExamen = 1, Nombre = "Modificado", Descripcion = "Nueva desc" };
        var response = await _repository.ActualizarExamen(updated);

        Assert.Equal(0, response.CodigoRetorno);
        var fromDb = await _context.Examenes.FindAsync(1);
        Assert.Equal("Modificado", fromDb!.Nombre);
        Assert.Equal("Nueva desc", fromDb.Descripcion);
    }

    [Fact]
    public async Task ActualizarExamen_NoExiste_RetornaError()
    {
        var entity = new ExamenEntity { IdExamen = 999, Nombre = "X", Descripcion = "X" };

        var response = await _repository.ActualizarExamen(entity);

        Assert.Equal(-1, response.CodigoRetorno);
        Assert.Contains("no encontrado", response.DescripcionRetorno);
    }

    [Fact]
    public async Task EliminarExamen_Existente_EliminaRegistro()
    {
        _context.Examenes.Add(new ExamenEntity { IdExamen = 1, Nombre = "Borrar", Descripcion = "Desc" });
        await _context.SaveChangesAsync();

        var response = await _repository.EliminarExamen(1);

        Assert.Equal(0, response.CodigoRetorno);
        Assert.Empty(_context.Examenes);
    }

    [Fact]
    public async Task EliminarExamen_NoExiste_RetornaError()
    {
        var response = await _repository.EliminarExamen(999);

        Assert.Equal(-1, response.CodigoRetorno);
        Assert.Contains("no encontrado", response.DescripcionRetorno);
    }

    [Fact]
    public async Task AgregarYConsultar_FlujoCRUDCompleto()
    {
        var entity = new ExamenEntity { Nombre = "CRUD Test", Descripcion = "End to end" };
        await _repository.AgregarExamen(entity);

        var all = (await _repository.ConsultarExamen()).ToList();

        Assert.Single(all);
        Assert.Equal("CRUD Test", all[0].Nombre);
    }
}
