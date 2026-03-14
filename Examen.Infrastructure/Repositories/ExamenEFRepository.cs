using Examen.Domain.Entities;
using Examen.Domain.Interfaces;
using Examen.Domain.Models;
using Examen.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Examen.Infrastructure.Repositories;

public class ExamenEFRepository : IExamenRepository
{
    private readonly ExamenDbContext _context;

    public ExamenEFRepository(ExamenDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ExamenEntity>> ConsultarExamen()
    {
        return await _context.Examenes.AsNoTracking().ToListAsync();
    }

    public async Task<OperationResponse> AgregarExamen(ExamenEntity examen)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.Examenes.Add(examen);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new OperationResponse
            {
                CodigoRetorno = 0,
                DescripcionRetorno = "Examen agregado exitosamente"
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new OperationResponse
            {
                CodigoRetorno = -1,
                DescripcionRetorno = $"Error al agregar: {ex.Message}"
            };
        }
    }

    public async Task<OperationResponse> ActualizarExamen(ExamenEntity examen)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var existing = await _context.Examenes.FindAsync(examen.IdExamen);
            if (existing == null)
            {
                return new OperationResponse
                {
                    CodigoRetorno = -1,
                    DescripcionRetorno = "Examen no encontrado"
                };
            }

            existing.Nombre = examen.Nombre;
            existing.Descripcion = examen.Descripcion;
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new OperationResponse
            {
                CodigoRetorno = 0,
                DescripcionRetorno = "Examen actualizado exitosamente"
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new OperationResponse
            {
                CodigoRetorno = -1,
                DescripcionRetorno = $"Error al actualizar: {ex.Message}"
            };
        }
    }

    public async Task<OperationResponse> EliminarExamen(int idExamen)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var existing = await _context.Examenes.FindAsync(idExamen);
            if (existing == null)
            {
                return new OperationResponse
                {
                    CodigoRetorno = -1,
                    DescripcionRetorno = "Examen no encontrado"
                };
            }

            _context.Examenes.Remove(existing);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new OperationResponse
            {
                CodigoRetorno = 0,
                DescripcionRetorno = "Examen eliminado exitosamente"
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return new OperationResponse
            {
                CodigoRetorno = -1,
                DescripcionRetorno = $"Error al eliminar: {ex.Message}"
            };
        }
    }
}
