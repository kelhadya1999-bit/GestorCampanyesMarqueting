using GestorCampanyesMarqueting.Data;
using GestorCampanyesMarqueting.Models;
using GestorCampanyesMarqueting.Models.DTOS;
using Microsoft.EntityFrameworkCore;


namespace GestorCampanyesMarqueting.Repositoris
{
    public class CampanyaRepository : ICampanyaRepository

    {
        private readonly CampanyesDbContext _dbContext;

        public CampanyaRepository(CampanyesDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        //Lleguir campanyes
        public async Task<List<CampanyaResponseDTO>> GetAllAsync(EstatCampanya? estat = null)
        {
            var query = _dbContext.Campanyes.AsQueryable();

            if (estat.HasValue)
            {
                query = query.Where(c => c.Estat == estat.Value);
            }

            var campanyes = await query.ToListAsync();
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
                DataFi = campanyaRequestDTO.DataFi,
                //no dependre del valors per per defecte
                PressupostConsumit = 0,
                Estat = EstatCampanya.Esborrany
            };

            _dbContext.Campanyes.Add(campanya);
            await _dbContext.SaveChangesAsync();

            return CampanyaResponseDTO.ConvertirAcampanyaResponseDTO(campanya);
        }
        //Obtenir una campanya per Id
        public async Task<CampanyaResponseDTO?> GetCampanyaByIdAsync(Guid id)
        {
            var campanya = await _dbContext.Campanyes.FindAsync(id);
            return campanya is null ? null : CampanyaResponseDTO.ConvertirAcampanyaResponseDTO(campanya);
        }

        // Obtenir l'entitat per poder modificar-la
        public async Task<Campanya?> GetEntitatByIdAsync(Guid id)
        {
            return await _dbContext.Campanyes.FindAsync(id);
        }

        // Guardar canvis
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }


    }
}
