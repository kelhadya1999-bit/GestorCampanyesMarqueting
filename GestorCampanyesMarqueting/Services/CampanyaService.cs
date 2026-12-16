using GestorCampanyesMarqueting.Exceptions;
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
            // Comprobar si la campanya existeix?
            var campanya = await _repository.GetEntitatByIdAsync(id)
                ?? throw new CampanyaNoTrobadaException(id);

            // Si la campanya està finalitzada, no es pot canviar l'estat
            if (campanya.Estat == EstatCampanya.Finalitzada)
                throw new OperacioNoPermesaException("Una campanya finalitzada no pot canviar d'estat.");

            // Només activar o pausar manualment
            if (nouEstat != EstatCampanya.Activa && nouEstat != EstatCampanya.Pausada)
                throw new EstatNoValidException("Només es pot canviar manualment a ACTIVA o PAUSADA.");

            // Condicions per activar
            if (nouEstat == EstatCampanya.Activa)
            {
                var ara = _timeProvider.GetUtcNow().UtcDateTime;

                if (campanya.DataFi < ara)
                    throw new OperacioNoPermesaException("No es pot activar una campanya amb la data de fi superada.");

                if (campanya.PressupostConsumit >= campanya.PressupostTotal)
                    throw new OperacioNoPermesaException("No es pot activar una campanya amb el pressupost esgotat.");
            }

            campanya.Estat = nouEstat;
            await _repository.SaveChangesAsync();

            return CampanyaResponseDTO.ConvertirAcampanyaResponseDTO(campanya);
        }

        public async Task<CampanyaResponseDTO> ConsumirPressupostAsync(Guid id, decimal import)
        {
            // L'import ha de ser positiu i amb màxim 2 decimals
            if (import <= 0)
                throw new ImportNoValidException("L'import a consumir ha de ser més gran que 0.");

            if (decimal.Round(import, 2) != import)
                throw new ImportNoValidException("L'import ha de tenir com a màxim 2 decimals.");

            // Comprovar si la campanya existeix
            var campanya = await _repository.GetEntitatByIdAsync(id)
                ?? throw new CampanyaNoTrobadaException(id);

            // Comprovar si la campanya està activa
            if (campanya.Estat != EstatCampanya.Activa)
                throw new OperacioNoPermesaException("Només es pot consumir pressupost d'una campanya activa.");

            // La campanya ha d'estar dins del període de vigència
            var ara = _timeProvider.GetUtcNow().UtcDateTime;
            if (ara < campanya.DataInici || ara > campanya.DataFi)
                throw new OperacioNoPermesaException("La campanya no està dins del seu període de vigència.");

            // El consum no pot superar el pressupost total
            if (campanya.PressupostConsumit + import > campanya.PressupostTotal)
                throw new OperacioNoPermesaException("El consum supera el pressupost total de la campanya.");

            campanya.PressupostConsumit += import;

            // Si s'esgota el pressupost, finalitza la campanya automàticament
            if (campanya.PressupostConsumit == campanya.PressupostTotal)
                campanya.Estat = EstatCampanya.Finalitzada;

            // Un sol guardat: el consum i el canvi d'estat van junts
            await _repository.SaveChangesAsync();

            return CampanyaResponseDTO.ConvertirAcampanyaResponseDTO(campanya);
        }
    }
}
