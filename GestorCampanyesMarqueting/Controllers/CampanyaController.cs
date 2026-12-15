using GestorCampanyesMarqueting.Models.DTOS;
using GestorCampanyesMarqueting.Repositoris;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GestorCampanyesMarqueting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampanyaController : ControllerBase
    {
        private readonly ICampanyaRepository _campanyaRepository;

        public CampanyaController(ICampanyaRepository campanyaRepository)
        {
            _campanyaRepository = campanyaRepository;
        }

        // GET: api/Campanya
        [HttpGet]
        public async Task<ActionResult<List<CampanyaResponseDTO>>> GetAllCampanyesAsync()
        {
            var campanyes = await _campanyaRepository.GetAllAsync();
            return Ok(campanyes);
        }

        // POST: api/Campanya
        [HttpPost]
        public async Task<ActionResult<CampanyaResponseDTO>> AddCampanyaAsync(CampanyaRequestDto campanyaRequestDto)
        {
            //Comprovar si ja existeix una campanya amb el mateix nom
            var nom = campanyaRequestDto.Nom;
            if(await _campanyaRepository.GetAllAsync() is List<CampanyaResponseDTO> campanyes)
            {
                if (campanyes.Any(c => c.Nom.Equals(nom, StringComparison.OrdinalIgnoreCase)))
                {
                    return Conflict($"Ja existeix una campanya amb el nom '{nom}'.");
                }
            }
            // La data de fi ha de ser estrictament posterior a la d'inici
            if (campanyaRequestDto.DataFi <= campanyaRequestDto.DataInici)
            {
                return BadRequest("La data de fi ha de ser posterior a la data d'inici.");
            }

            // El pressupost total ha de ser més gran que 0
            if (campanyaRequestDto.PressupostTotal <= 0)
            {
                return BadRequest("El pressupost total ha de ser més gran que 0.");
            }
            var campanya = await _campanyaRepository.AddAsync(campanyaRequestDto);
            return CreatedAtAction(nameof(ObtenirCampanyaPerId), new { id = campanya.Id }, campanya);
        }

        //
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CampanyaResponseDTO>> ObtenirCampanyaPerId(Guid id)
        {
            var campanya = await _campanyaRepository.GetCampanyaByIdAsync(id);
            return campanya is null ? NotFound() : campanya;
        }
    }
}
