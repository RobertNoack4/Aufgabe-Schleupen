using Aufgabe_API.Data;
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
                    return NotFound($"No Person found matching {name}");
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
                    return BadRequest("ID must be greater than 0");
                }

                var person = await _dbContext.Personen.FirstOrDefaultAsync(x => x.PersonID == id);
                if (person == null)
                {
                    return NotFound($"No Person found with ID {id}");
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
                    return BadRequest("New Person data is required");
                }

                if (personUpdateNameDTO.PersonID != id)
                {
                    return BadRequest("PersonID in URL and PersonID in Data need to match");
                }

                if (String.IsNullOrEmpty(personUpdateNameDTO.Name))
                {
                    return BadRequest("New Name can not be empty");
                }

                if (String.IsNullOrEmpty(personUpdateNameDTO.Vorname))
                {
                    return BadRequest("New Vorname can not be empty");
                }

                var person = await _dbContext.Personen.FirstOrDefaultAsync(x => x.PersonID == id);

                if (person == null)
                {
                    return NotFound($"No Person with PersonID {id} has been found");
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
