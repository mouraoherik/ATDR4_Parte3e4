using System.ComponentModel.DataAnnotations;

namespace ATDR4_Parte3e4.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }

    public List<Reserva> Reservas { get; set; } = new();
}