using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ATDR4_Parte3e4.Models;

public class PacoteTuristico
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime DataInicio { get; set; }
    
    [Range(1,100)]
    public int CapacidadeMaxima { get; set; }
    public decimal Preco { get; set; }

    public List<Destino> Destinos { get; set; } = new();
}