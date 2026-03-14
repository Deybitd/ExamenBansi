using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen.Domain.Entities;

[Table("tblExamen")]
public class ExamenEntity
{
    [Key]
    [Column("idExamen")]
    public int IdExamen { get; set; }

    [Column("Nombre")]
    [Required]
    [MaxLength(200)]
    public string Nombre { get; set; } = string.Empty;

    [Column("Descripcion")]
    [MaxLength(500)]
    public string Descripcion { get; set; } = string.Empty;
}
