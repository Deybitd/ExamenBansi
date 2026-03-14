using Examen.Application.DTOs;
using Examen.Application.Interfaces;
using Examen.Domain.Entities;
using Examen.Domain.Interfaces;

namespace Examen.Application.Services;

public class ExamenService : IExamenService
{
    private readonly IExamenRepository _repository;

    public ExamenService(IExamenRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ExamenDto>> ConsultarExamen()
    {
        var entities = await _repository.ConsultarExamen();
        return entities.Select(e => new ExamenDto
        {
            IdExamen = e.IdExamen,
            Nombre = e.Nombre,
            Descripcion = e.Descripcion
        });
    }

    public async Task<OperationResponseDto> AgregarExamen(ExamenDto dto)
    {
        var entity = new ExamenEntity
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion
        };

        var result = await _repository.AgregarExamen(entity);
        return new OperationResponseDto
        {
            CodigoRetorno = result.CodigoRetorno,
            DescripcionRetorno = result.DescripcionRetorno
        };
    }

    public async Task<OperationResponseDto> ActualizarExamen(ExamenDto dto)
    {
        var entity = new ExamenEntity
        {
            IdExamen = dto.IdExamen,
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion
        };

        var result = await _repository.ActualizarExamen(entity);
        return new OperationResponseDto
        {
            CodigoRetorno = result.CodigoRetorno,
            DescripcionRetorno = result.DescripcionRetorno
        };
    }

    public async Task<OperationResponseDto> EliminarExamen(int idExamen)
    {
        var result = await _repository.EliminarExamen(idExamen);
        return new OperationResponseDto
        {
            CodigoRetorno = result.CodigoRetorno,
            DescripcionRetorno = result.DescripcionRetorno
        };
    }
}
