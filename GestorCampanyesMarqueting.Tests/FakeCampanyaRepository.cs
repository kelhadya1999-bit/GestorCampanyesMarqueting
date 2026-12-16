using GestorCampanyesMarqueting.Models;
using GestorCampanyesMarqueting.Models.DTOS;
using GestorCampanyesMarqueting.Repositoris;

namespace GestorCampanyesMarqueting.Tests
{
	// Repositori fals en memòria: permet provar el servei sense base de dades
	public class FakeCampanyaRepository : ICampanyaRepository
	{
		private readonly List<Campanya> _campanyes = new();

		// Quantes vegades s'ha guardat (per comprovar que no es guarda si hi ha error)
		public int SaveChangesCridades { get; private set; }

		public void Afegir(Campanya campanya) => _campanyes.Add(campanya);

		public Task<Campanya?> GetEntitatByIdAsync(Guid id)
			=> Task.FromResult(_campanyes.FirstOrDefault(c => c.Id == id));

		public Task SaveChangesAsync()
		{
			SaveChangesCridades++;
			return Task.CompletedTask;
		}

		// El servei no fa servir aquests mètodes
		public Task<List<CampanyaResponseDTO>> GetAllAsync(EstatCampanya? estat = null)
			=> throw new NotImplementedException();

		public Task<CampanyaResponseDTO> AddAsync(CampanyaRequestDto campanyaRequestDto)
			=> throw new NotImplementedException();

		public Task<CampanyaResponseDTO?> GetCampanyaByIdAsync(Guid id)
			=> throw new NotImplementedException();
	}
}