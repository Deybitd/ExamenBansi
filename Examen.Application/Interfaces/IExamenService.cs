using Examen.Application.DTOs;

namespace Examen.Application.Interfaces;

public interface IExamenService
{
    Task<IEnumerable<ExamenDto>> ConsultarExamen();
    Task<OperationResponseDto> AgregarExamen(ExamenDto dto);
    Task<OperationResponseDto> ActualizarExamen(ExamenDto dto);
    Task<OperationResponseDto> EliminarExamen(int idExamen);
}
