using System.ComponentModel.DataAnnotations;

namespace ATDR4_Parte3e4.Models;

public class Reserva
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }
    
    public int PacoteTuristicoId { get; set; }
    
   
    public PacoteTuristico? PacoteTuristico { get; set; }
    [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:dd/MM/yyyy}")]
    public DateTime DataReserva { get; set; }
    
    public DateTime? DeletedAt { get; set; }
}