using Examen.Domain.Entities;
using Examen.Domain.Models;

namespace Examen.Domain.Interfaces;

public interface IExamenRepository
{
    Task<IEnumerable<ExamenEntity>> ConsultarExamen();
    Task<OperationResponse> AgregarExamen(ExamenEntity examen);
    Task<OperationResponse> ActualizarExamen(ExamenEntity examen);
    Task<OperationResponse> EliminarExamen(int idExamen);
}
