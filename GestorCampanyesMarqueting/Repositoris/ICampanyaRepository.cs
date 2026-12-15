
using GestorCampanyesMarqueting.Models.DTOS;

namespace GestorCampanyesMarqueting.Repositoris
{
    public interface ICampanyaRepository
    {
        //Obtenir totes les campanyes
        Task<List<CampanyaResponseDTO>>GetAllAsync();

        //Afegir una nova campanya
        Task<CampanyaResponseDTO> AddAsync(CampanyaRequestDto campanyaRequestDto);

        //Obtenir una campanya per Id
        Task<CampanyaResponseDTO?> GetCampanyaByIdAsync(Guid id);
    }
}
