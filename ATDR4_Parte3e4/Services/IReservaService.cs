using ATDR4_Parte3e4.Models;

namespace ATDR4_Parte3e4.Services;

public interface IReservaService
{
    Task<List<Reserva>> GetAllAsync();
    
    Task<bool> VerificaReservaComOMesmoPacote(Reserva reserva);
    
    Task<bool> PacoteLotado(Reserva reserva);
    
    Task<bool> DataDisponivel(Reserva reserva);
}