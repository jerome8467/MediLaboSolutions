using Factory.Engine.Dto.Error;
using Factory.Engine.Dto.Historic;
using Factory.Engine.Models.Historic;
using Factory.Engine.Outils;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using Factory.Ressource;

namespace Factory.Engine.Service
{

    /// <summary>
    /// Client of the Historic microservice. Each method sends the request, logs the call,
    /// and converts the answer into a ServiceResult (errors converted into the single ErrorDto format).
    /// </summary>
    public class HistoricService : IHistoricService
    {
        private readonly HttpClient _httpClient;
        private readonly IOutgoingCallLogger _logger;
        private readonly IErrorService _errorService;
        private readonly ILogger<HistoricService> _applicationLogger;

        public HistoricService(HttpClient httpClient, IOutgoingCallLogger logger, IErrorService errorService, ILogger<HistoricService> applicationLogger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _errorService = errorService;
            _applicationLogger = applicationLogger;
        }

        /// <summary>
        /// Gets all the notes of a patient from Historic. An empty list is a normal answer.
        /// </summary>
        /// <param name="patientId">The id of the patient.</param>
        /// <param name="token">The bearer token of the connected user.</param>
        /// <returns>The notes of the patient, or the errors and their status code.</returns>
        public async Task<ServiceResult<List<NoteDto>>> GetAllNotesByPatientId(int patientId, string token)
        {
            ServiceResult<List<NoteDto>> result = new ServiceResult<List<NoteDto>>();

            string url = "Historic/GetNotesByPatientId/" + patientId;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Get, url);
            requete.Headers.Add("Authorization", token);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, "Historic", _applicationLogger);

            await _logger.LogCall("Historic", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            // An empty list [] is a normal answer (patient without note), null is not
            List<NoteDto>? notes = await reponse.Content.ReadFromJsonAsync<List<NoteDto>>();
            if (notes == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponseHistoric);
                return result;
            }

            result.Data = notes;
            return result;
        }

        /// <summary>
        /// Sends a new note to Historic.
        /// </summary>
        /// <param name="model">The patient id and the commentary.</param>
        /// <param name="token">The bearer token of the connected user.</param>
        /// <returns>The created note, or the errors and their status code.</returns>
        public async Task<ServiceResult<NoteDto>> AddNote(NoteModel model, string token)
        {
            ServiceResult<NoteDto> result = new ServiceResult<NoteDto>();

            string url = "Historic/Create";

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(model);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, "Historic", _applicationLogger);

            await _logger.LogCall("Historic", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            NoteDto? noteDto = await reponse.Content.ReadFromJsonAsync<NoteDto>();
            if (noteDto == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponseHistoric);
                return result;
            }

            result.Data = noteDto;
            return result;
        }

        /// <summary>
        /// Sends the new commentary of a note to Historic.
        /// </summary>
        /// <param name="model">The new commentary.</param>
        /// <param name="noteId">The id of the note.</param>
        /// <param name="token">The bearer token of the connected user.</param>
        /// <returns>The updated note, or the errors and their status code.</returns>
        public async Task<ServiceResult<NoteDto>> UpdateNote(NoteModelForUpdate model, string noteId, string token)
        {
            ServiceResult<NoteDto> result = new ServiceResult<NoteDto>();

            string url = "Historic/Update/" + noteId;

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Put, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(model);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, "Historic", _applicationLogger);

            await _logger.LogCall("Historic", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            NoteDto? noteDto = await reponse.Content.ReadFromJsonAsync<NoteDto>();
            if (noteDto == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponseHistoric);
                return result;
            }

            result.Data = noteDto;
            return result;
        }

    }
}
