using Aufgabe_API.Data;
using Aufgabe_API.Model;
using Aufgabe_DTO.Person;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Aufgabe_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonenController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly IMapper _mapper;

        public PersonenController(ApplicationDBContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PersonPartialDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<PersonPartialDTO>>> GetPersonen()
        {
            try
            {
                var personen = await _dbContext.Personen.ToListAsync();
                var dtoResponse = _mapper.Map<List<PersonPartialDTO>>(personen);
                return Ok(dtoResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("by-name/{name}")]
        [ProducesResponseType(typeof(IEnumerable<PersonPartialDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<IEnumerable<PersonPartialDTO>>> GetPersonenByName(string name)
        {
            try
            {
                var personen = await _dbContext.Personen.Where(x => x.Name_Groß.Contains(name)).ToListAsync();

                if(personen == null || personen.Count < 1)
                {
                    return NotFound($"Es konnte keine Person gefunden werden deren Name {name} enthält");
                }

                var dtoResponse = _mapper.Map<List<PersonPartialDTO>>(personen);
                return Ok(dtoResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PersonCompleteDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PersonCompleteDTO>> GetPersonById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Die PersonID muss größer als 0 sein");
                }

                var person = await _dbContext.Personen.FirstOrDefaultAsync(x => x.PersonID == id);
                if (person == null)
                {
                    return NotFound($"Es konnte keine Person mit der ID {id} gefunden werden");
                }

                var dtoResponse = _mapper.Map<PersonCompleteDTO>(person);
                return Ok(dtoResponse);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(PersonCompleteDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(object), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(object), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(object), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<PersonCompleteDTO>> UpdatePersonName(int id, PersonUpdateNameDTO personUpdateNameDTO)
        {
            try
            {
                if (personUpdateNameDTO == null)
                {
                    return BadRequest("Die Daten zur Namensaktualisierung fehlen");
                }

                if (id <= 0)
                {
                    return BadRequest("Die PersonID muss größer als 0 sein");
                }

                if (personUpdateNameDTO.PersonID != id)
                {
                    return BadRequest("Die PersonID in der URL und die PersonID in den Daten sind nicht gleich");
                }

                if (String.IsNullOrEmpty(personUpdateNameDTO.Name))
                {
                    return BadRequest("Der neue Name darf nicht leer sein");
                }

                if (String.IsNullOrEmpty(personUpdateNameDTO.Vorname))
                {
                    return BadRequest("Der neue Vorname darf nicht leer sein");
                }

                var person = await _dbContext.Personen.FirstOrDefaultAsync(x => x.PersonID == id);

                if (person == null)
                {
                    return NotFound($"Es konnte keine Person mit der ID {id} gefunden werden");
                }

                person.Name = personUpdateNameDTO.Name;
                person.Vorname = personUpdateNameDTO.Vorname;
                person.Name_Groß = $"{personUpdateNameDTO.Name.ToUpper()} {personUpdateNameDTO.Vorname.ToUpper()}";

                await _dbContext.SaveChangesAsync();
                return Ok(person);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }
    }
}
