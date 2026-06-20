using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ItesWebApi.Models;

public class Producto
{
    public int Id { get; set; }
    [MaxLength(100)]
    public string Nombre { get; set; }    
    public decimal Precio { get; set; } = decimal.Zero;
    public int Stock { get; set; }
    [MaxLength(255)]
    public string UrlImagen { get; set; }
    [ForeignKey("Categoria")]
    public int? IdCategoria { get; set; }
    public Categoria? Categoria { get; set; }

}
