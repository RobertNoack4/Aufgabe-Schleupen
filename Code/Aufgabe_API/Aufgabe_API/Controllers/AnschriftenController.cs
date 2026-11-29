using Aufgabe_API.Data;
using Aufgabe_API.Model;
using Aufgabe_DTO.Anschrift;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe_API.Controllers
{
    [Route("api/[Controller]")]
    [ApiController]
    public class AnschriftenController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;

        public AnschriftenController(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        [HttpGet("{personID:int}")]
        [ProducesResponseType(typeof(IEnumerable<AnschriftDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<AnschriftDTO>>> GetAnschriftenByPersonID(int personID)
        {
            try
            {
                if (personID <= 0)
                {
                    return BadRequest("Die PersonID muss größer als 0 sein");
                }

                var anschriften = await _dbContext.Anschrift.Where(x => x.PersonID == personID).ToListAsync();
                var dtoResponse = _mapper.Map<List<AnschriftDTO>>(anschriften);

                return Ok(dtoResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpPost("{personID:int}")]
        [ProducesResponseType(typeof(AnschriftDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AnschriftDTO>> CreateAnschrift(int personID, AnschriftCreateDTO anschriftCreateDTO)
        {
            try
            {
                if (personID <= 0)
                {
                    return BadRequest("Die PersonID muss größer als 0 sein");
                }

                if (anschriftCreateDTO == null)
                {
                    return BadRequest("Die Daten zur Anschriftenerstellung fehlen");
                }

                if(String.IsNullOrEmpty(anschriftCreateDTO.Straße))
                {
                    return BadRequest("Das Feld Straße darf nicht leer sein");
                }

                if(String.IsNullOrEmpty(anschriftCreateDTO.Hausnummer))
                {
                    return BadRequest("Das Feld Hausnummer darf nicht leer sein");
                }

                if(String.IsNullOrEmpty(anschriftCreateDTO.Ort))
                {
                    return BadRequest("Das Feld Ort darf nicht leer sein");
                }

                if(String.IsNullOrEmpty(anschriftCreateDTO.Postleitzahl))
                {
                    return BadRequest("Das Feld Postleitzahl darf nicht leer sein");
                }

                var person = await _dbContext.Personen.FirstOrDefaultAsync(x => x.PersonID == personID);
                if (person == null)
                {
                    return NotFound($"Es konnte keine Person mit der ID {personID} gefunden werden");
                }

                Anschrift anschrift = _mapper.Map<Anschrift>(anschriftCreateDTO);
                await _dbContext.Anschrift.AddAsync(anschrift);
                await _dbContext.SaveChangesAsync();

                var anschriftDTO = _mapper.Map<AnschriftDTO>(anschrift);

                return CreatedAtAction(nameof(CreateAnschrift),anschriftDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<object>> DeleteAnschrift(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Die AnschriftID muss größer als 0 sein");
                }

                var anschrift = await _dbContext.Anschrift.FirstOrDefaultAsync(x => x.AnschriftID == id);

                if (anschrift == null)
                {
                    return NotFound($"Es konnte keine Anschrift mit der ID {id} gefunden werden");
                }

                _dbContext.Anschrift.Remove(anschrift);
                await _dbContext.SaveChangesAsync();

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
