
using GestorCampanyesMarqueting.Models.DTOS;

namespace GestorCampanyesMarqueting.Repositoris.cs
{
    public interface ICampanyaRepository
    {
        //Obtenir totes les campanyes
        Task<List<CampanyaResponseDTO>>GetAllAsync();

        //Afegir una nova campanya
        Task<CampanyaResponseDTO> AddAsync(CampanyaRequestDto campanyaRequestDto);
    }
}
