using GestorCampanyesMarqueting.Models;
using GestorCampanyesMarqueting.Models.DTOS;
using GestorCampanyesMarqueting.Repositoris;
using Microsoft.AspNetCore.Mvc;
using GestorCampanyesMarqueting.Services;

namespace GestorCampanyesMarqueting.Controllers
{
    [Route("campaigns")]
    [ApiController]
    public class CampanyaController : ControllerBase
    {
        private readonly ICampanyaRepository _campanyaRepository;
        private readonly ICampanyaService _campanyaService;

        public CampanyaController(ICampanyaRepository campanyaRepository, ICampanyaService campanyaService)
        {
            _campanyaRepository = campanyaRepository;
            _campanyaService = campanyaService;
        }

        
        [HttpGet]
        public async Task<ActionResult<List<CampanyaResponseDTO>>> GetAllCampanyesAsync([FromQuery] EstatCampanya? estat)
        {
            var campanyes = await _campanyaRepository.GetAllAsync(estat);
            return Ok(campanyes);
        }

        
        [HttpPost]
        public async Task<ActionResult<CampanyaResponseDTO>> AddCampanyaAsync(CampanyaRequestDto campanyaRequestDto)
        {
            
            // La data de fi ha de ser estrictament posterior a la d'inici
            if (campanyaRequestDto.DataFi <= campanyaRequestDto.DataInici)
            {
                
                return Problem(
                title: "Dades no vàlides",
                detail: "La data de fi ha de ser posterior a la data d'inici.",
                statusCode: StatusCodes.Status400BadRequest);
            }

            // El pressupost total ha de ser més gran que 0
            if (campanyaRequestDto.PressupostTotal <= 0)
            {
                return Problem(
                    title: "Dades no vàlides",
                    detail: "El pressupost total ha de ser més gran que 0.",
                    statusCode: StatusCodes.Status400BadRequest);
            }
            var campanya = await _campanyaRepository.AddAsync(campanyaRequestDto);
            return CreatedAtAction(nameof(ObtenirCampanyaPerId), new { id = campanya.Id }, campanya);
        }

        
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CampanyaResponseDTO>> ObtenirCampanyaPerId(Guid id)
        {
            var campanya = await _campanyaRepository.GetCampanyaByIdAsync(id);
            return campanya is null ? NotFound() : campanya;
        }

        // PATCH: campaigns/{id}/status
        [HttpPatch("{id:guid}/status")]
        public async Task<ActionResult<CampanyaResponseDTO>> CanviarEstatAsync(Guid id, CanviEstatRequestDto dto)
        {
            var campanya = await _campanyaService.CanviarEstatAsync(id, dto.Estat);
            return Ok(campanya);
        }

        // POST: campaigns/{id}/consume
        [HttpPost("{id:guid}/consume")]
        public async Task<ActionResult<CampanyaResponseDTO>> ConsumirPressupostAsync(Guid id, ConsumirPressupostRequestDto dto)
        {
            var campanya = await _campanyaService.ConsumirPressupostAsync(id, dto.Import);
            return Ok(campanya);
        }
    }
}
