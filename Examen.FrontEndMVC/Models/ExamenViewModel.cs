using System.ComponentModel.DataAnnotations;
using Examen.Application.DTOs;

namespace Examen.FrontEndMVC.Models;

public class ExamenIndexViewModel
{
    public IEnumerable<ExamenDto> Examenes { get; set; } = Enumerable.Empty<ExamenDto>();
    public string MetodoActual { get; set; } = "EF";
    public string? Mensaje { get; set; }
    public bool? Exito { get; set; }
}

public class ExamenFormModel
{
    public int IdExamen { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(500, ErrorMessage = "La descripción no puede exceder 500 caracteres.")]
    public string Descripcion { get; set; } = string.Empty;

    public string Metodo { get; set; } = "EF";
}
