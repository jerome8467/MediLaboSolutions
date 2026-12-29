using Front.Engine.Dto.Error;
using Front.Engine.Dto.Historic;
using Front.Engine.Outils;
using Front.Engine.Service.Interface;
using Front.Engine.Service.Result;
using Front.Models.Historic;
using System.Net.Http.Headers;

namespace Front.Engine.Service
{
    public class HistoricService : IHistoricService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<HistoricService> _logger;

        public HistoricService(HttpClient httpClient, ILogger<HistoricService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        /// <summary>
        /// Sends a new note.
        /// </summary>
        /// <param name="note">The note entered in the modal.</param>
        /// <param name="token">The JWT token of the connected user.</param>
        /// <returns>The created note, or the errors.</returns>
        public async Task<ServiceResult<NoteDto, List<ErrorDto>>> AddNote(NoteViewModel note, string token)
        {
            ServiceResult<NoteDto, List<ErrorDto>> result = new ServiceResult<NoteDto, List<ErrorDto>>();

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, "Historic/Create");
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            requete.Content = JsonContent.Create(note);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, _logger);

            if (!reponse.IsSuccessStatusCode)
                result.Error = await reponse.Content.ReadFromJsonAsync<List<ErrorDto>>();
            else
                result.Data = await reponse.Content.ReadFromJsonAsync<NoteDto>();

            return result;
        }

        /// <summary>
        /// Sends the new commentary of a note.
        /// </summary>
        /// <param name="note">The note entered in the modal.</param>
        /// <param name="noteId">The id of the note.</param>
        /// <param name="token">The JWT token of the connected user.</param>
        /// <returns>The updated note, or the errors.</returns>
        public async Task<ServiceResult<NoteDto, List<ErrorDto>>> UpdateNote(NoteViewModel note, string noteId, string token)
        {
            ServiceResult<NoteDto, List<ErrorDto>> result = new ServiceResult<NoteDto, List<ErrorDto>>();

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Put, "Historic/Update/" + noteId);
            requete.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            requete.Content = JsonContent.Create(note);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, _logger);

            if (!reponse.IsSuccessStatusCode)
                result.Error = await reponse.Content.ReadFromJsonAsync<List<ErrorDto>>();
            else
                result.Data = await reponse.Content.ReadFromJsonAsync<NoteDto>();

            return result;
        }
    }
}