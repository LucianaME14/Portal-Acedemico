using System.ComponentModel.DataAnnotations;

namespace PortalAcademico.Models;

public class Curso
{
    public int Id { get; set; }

    [Required]
    public string Codigo { get; set; }

    [Required]
    public string Nombre { get; set; }

    [Range(1, int.MaxValue)]
    public int Creditos { get; set; }

    [Range(1, int.MaxValue)]
    public int CupoMaximo { get; set; }

    [Required]
    public DateTime HorarioInicio { get; set; }

    [Required]
    public DateTime HorarioFin { get; set; }

    public bool Activo { get; set; } = true;

    public List<Matricula> Matriculas { get; set; } = new();
}