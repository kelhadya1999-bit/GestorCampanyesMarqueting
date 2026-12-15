using GestorCampanyesMarqueting.Data;
using GestorCampanyesMarqueting.Models;
using GestorCampanyesMarqueting.Models.DTOS;
using Microsoft.EntityFrameworkCore;


namespace GestorCampanyesMarqueting.Repositoris.cs
{
    public class CampanyaRepository : ICampanyaRepository

    {
        private readonly CampanyesDbContext _dbContext;

        public CampanyaRepository(CampanyesDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        //Lleguir campanyes
        public async Task<List<CampanyaResponseDTO>> GetAllAsync()
        { 
          var campanyes = await _dbContext.Campanyes.ToListAsync();
            return campanyes.Select(CampanyaResponseDTO.ConvertirAcampanyaResponseDTO).ToList();

        }
        // insertar campanya
        public async Task<CampanyaResponseDTO> AddAsync(CampanyaRequestDto campanyaRequestDTO)
        {
            var campanya = new Campanya
            {
                Nom = campanyaRequestDTO.Nom,
                PressupostTotal = campanyaRequestDTO.PressupostTotal,
                DataInici = campanyaRequestDTO.DataInici,
                DataFi = campanyaRequestDTO.DataFi
            };

            _dbContext.Campanyes.Add(campanya);
            await _dbContext.SaveChangesAsync();

            return CampanyaResponseDTO.ConvertirAcampanyaResponseDTO(campanya);


        }

        
    }
}
