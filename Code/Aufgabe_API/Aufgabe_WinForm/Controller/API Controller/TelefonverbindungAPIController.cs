using Aufgabe_DTO.TelefonVerbindung;
using Aufgabe_WinForm.Helper;
using Aufgabe_WinForm.Services.IServices;

namespace Aufgabe_WinForm.Controller.API_Controller
{
    internal class TelefonverbindungAPIController
    {
        private readonly ITelefonverbindungsService _telefonverbindungsService;

        public TelefonverbindungAPIController(ITelefonverbindungsService telefonverbindungsService)
        {
            _telefonverbindungsService = telefonverbindungsService;
        }

        public async Task<List<TelefonverbindungDTO>> GetTelefonverbindungByPersonIDAsync(int personID)
        {
            try
            {
                return await _telefonverbindungsService.GetTelefonverbindungenByPersonID<List<TelefonverbindungDTO>>(personID);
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

        public async Task<TelefonverbindungDTO> CreateTelefonverbindungAsync(TelefonverbindungCreateDTO telefonverbindungCreateDTO)
        {
            try
            {
                return await _telefonverbindungsService.CreateTelefonverbindung<TelefonverbindungDTO>(telefonverbindungCreateDTO);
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

        public async Task<object> DeleteTelefonverbindungAsync(int id)
        {
            try
            {
                return await _telefonverbindungsService.DeleteTelefonverbindung<object>(id);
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
