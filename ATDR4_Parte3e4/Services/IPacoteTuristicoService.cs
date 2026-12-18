using ATDR4_Parte3e4.Models;

namespace ATDR4_Parte3e4.Services;

public interface IPacoteTuristicoService
{
    Task<List<PacoteTuristico>> FindAllAsync();
}