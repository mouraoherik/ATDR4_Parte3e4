using ATDR4_Parte3e4.Data;
using ATDR4_Parte3e4.Models;
using Microsoft.EntityFrameworkCore;

namespace ATDR4_Parte3e4.Services;

public class ReservaService : IReservaService
{
    private readonly ATDR4Context _context;

    public ReservaService(ATDR4Context context)
    {
        _context = context;
    }

    public async Task<List<Reserva>> GetAllAsync()
    {
        return await _context.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .ToListAsync();
    }

    
    // Um cliente pode realizar várias reservas, mas não pode reservar o mesmo pacote mais de uma vez para a mesma data.
    public async Task<bool> VerificaReservaComOMesmoPacote(Reserva input)
    {
        return _context.Reservas.Any(r => r.PacoteTuristicoId == input.PacoteTuristicoId 
                                          && r.ClienteId == input.ClienteId 
                                          && r.DataReserva.Date == input.DataReserva.Date);
    }

    
    // Cada pacote turístico tem um número máximo de participantes; ao atingir esse número, novas reservas são bloqueadas.
    // Apenas pacotes com data futura e vagas disponíveis podem ser reservados.
    public async Task<bool> PacoteLotado(Reserva input)
    {
        var contagem = await _context.Reservas.CountAsync(r => r.PacoteTuristicoId == input.PacoteTuristicoId);

        var pacoteTuristico = await _context.PacotesTuristicos.FirstOrDefaultAsync(p => p.Id == input.PacoteTuristicoId);

        if (contagem >= pacoteTuristico.CapacidadeMaxima)
        {
            return true;
        }
        return false;
    }

    // Apenas pacotes com data futura e vagas disponíveis podem ser reservados.
    public async Task<bool> DataDisponivel(Reserva input)
    {
        var pacoteTuristico = await _context.PacotesTuristicos.FirstOrDefaultAsync(p => p.Id == input.PacoteTuristicoId);

        if (input.DataReserva.Date > pacoteTuristico.DataInicio.Date)
        {
            return true;
        }
        return false;
    }
    
}