using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LAB8_DIEGO_API_C06225.Models;

[Table("persona")]
public class Persona
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required]
    [Column("nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [Column("numero_telefonico")]
    public string NumeroTelefonico { get; set; } = string.Empty;
}
