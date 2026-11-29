using Aufgabe_DTO.Person;
using Aufgabe_WinForm.Helper;
using Aufgabe_WinForm.Services.IServices;

namespace Aufgabe_WinForm.Controller
{
    internal class PersonenAPIController
    {
        private readonly IPersonenService _personenService;

        public PersonenAPIController(IPersonenService personenService)
        {
            _personenService = personenService;
        }

        public async Task<List<PersonPartialDTO>> GetPersonenAsync()
        {
            try
            {
                return await _personenService.GetPersonenAsync<List<PersonPartialDTO>>();
            }
            catch (HttpRequestException ex)
            {
                ErrorMessageHelper.ShowErrorMessage(ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                return null;
            }
        }

        public async Task<List<PersonPartialDTO>> GetPersonenByNameAsync(string name)
        {
            try
            {
                return await _personenService.GetPersonenByNameAsync<List<PersonPartialDTO>>(name);
            }
            catch (HttpRequestException ex)
            {
                if (ex.StatusCode != System.Net.HttpStatusCode.NotFound)
                {
                    ErrorMessageHelper.ShowErrorMessage(ex.Message);
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                return null;
            }
        }

        public async Task<PersonCompleteDTO> GetPersonByIdAsync(int id)
        {
            try
            {
                return await _personenService.GetPersonByIdAsync<PersonCompleteDTO>(id);
            }
            catch (HttpRequestException ex)
            {
                ErrorMessageHelper.ShowErrorMessage(ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                return null;
            }
        }

        public async Task<PersonCompleteDTO> UpdatePersonNameAsync(PersonUpdateNameDTO personUpdateNameDTO)
        {
            try
            {
                return await _personenService.UpdatePersonNameAsync<PersonCompleteDTO>(personUpdateNameDTO);
            }
            catch (HttpRequestException ex)
            {
                ErrorMessageHelper.ShowErrorMessage(ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected Error: {ex.Message}");
                return null;
            }
        }
    }
}
