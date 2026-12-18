using ATDR4_Parte3e4.Data;
using ATDR4_Parte3e4.Models;
using Microsoft.EntityFrameworkCore;

namespace ATDR4_Parte3e4.Services;

public class PacoteTuristicoService : IPacoteTuristicoService
{
    
    private readonly ATDR4Context _context;

    public PacoteTuristicoService(ATDR4Context context)
    {
        _context = context;
    }

    public async Task<List<PacoteTuristico>> FindAllAsync()
    {
        return await _context.PacotesTuristicos
            .Include(p => p.Destinos)
            .ToListAsync();
    }
}