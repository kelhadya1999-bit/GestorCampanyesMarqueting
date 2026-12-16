using GestorCampanyesMarqueting.Models;
using GestorCampanyesMarqueting.Models.DTOS;

namespace GestorCampanyesMarqueting.Services
{
    public interface ICampanyaService
    {
        Task<CampanyaResponseDTO> CanviarEstatAsync(Guid id, EstatCampanya nouEstat);
        Task<CampanyaResponseDTO> ConsumirPressupostAsync(Guid id, decimal import);
    }
}
