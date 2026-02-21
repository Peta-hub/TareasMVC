using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TareasMVC.Entidades;

public class ArchvioAdjunto
{
    public Guid Id { get; set; }
    public int TareaId { get; set; }
    public Tarea Tarea { get; set; }
    [Unicode(false)] //se usara varchar
    public string Url { get; set; }
    public string Titulo { get; set; }
    public int Orden { get; set; }
    public DateTime FechaCreacion { get; set; }
}
