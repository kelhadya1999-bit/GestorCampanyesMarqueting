using GestorCampanyesMarqueting.Models;
using GestorCampanyesMarqueting.Models.DTOS;
using GestorCampanyesMarqueting.Repositoris;
using static GestorCampanyesMarqueting.Exceptions.GestorCampanyesMarqueting;

namespace GestorCampanyesMarqueting.Services
{
    public class CampanyaService : ICampanyaService
    {
        private readonly ICampanyaRepository _repository;
        private readonly TimeProvider _timeProvider;

        public CampanyaService(ICampanyaRepository repository, TimeProvider timeProvider)
        {
            _repository = repository;
            _timeProvider = timeProvider;
        }

        public async Task<CampanyaResponseDTO> CanviarEstatAsync(Guid id, EstatCampanya nouEstat)
        {
            // 1. Existeix?
            var campanya = await _repository.GetEntitatByIdAsync(id)
                ?? throw new CampanyaNoTrobadaException(id);

            // 2. FINALITZADA no pot canviar sota cap concepte
            if (campanya.Estat == EstatCampanya.Finalitzada)
                throw new OperacioNoPermesaException("Una campanya finalitzada no pot canviar d'estat.");

            // 3. Només ACTIVA o PAUSADA manualment
            if (nouEstat != EstatCampanya.Activa && nouEstat != EstatCampanya.Pausada)
                throw new EstatNoValidException("Només es pot canviar manualment a ACTIVA o PAUSADA.");

            // 4. Condicions per activar
            if (nouEstat == EstatCampanya.Activa)
            {
                var ara = _timeProvider.GetUtcNow().UtcDateTime;

                if (campanya.DataFi <= ara)
                    throw new OperacioNoPermesaException("No es pot activar una campanya amb la data de fi superada.");

                if (campanya.PressupostConsumit >= campanya.PressupostTotal)
                    throw new OperacioNoPermesaException("No es pot activar una campanya amb el pressupost esgotat.");
            }

            campanya.Estat = nouEstat;
            await _repository.SaveChangesAsync();

            return CampanyaResponseDTO.ConvertirAcampanyaResponseDTO(campanya);
        }
    }
}
