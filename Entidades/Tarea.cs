using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace TareasMVC.Entidades;

public class Tarea
{
    public int Id { get; set; }
    [StringLength(250)]
    [Required]
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public int Orden { get; set; }
    public DateTime FechaCreacion { get; set; }
    public List<Paso> Pasos { get; set; }
    public List<ArchvioAdjunto> ArchvioAdjuntos { get; set; }
}
