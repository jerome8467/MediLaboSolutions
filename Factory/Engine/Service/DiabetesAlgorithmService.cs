using Factory.Engine.Dto.DiabetesAlgorithm;
using Factory.Engine.Dto.Error;
using Factory.Engine.Models;
using Factory.Engine.Outils;
using Factory.Engine.Service.Interface;
using Factory.Engine.Service.Result;
using Factory.Logger;
using Factory.Ressource;

namespace Factory.Engine.Service
{

    /// <summary>
    /// Client of the DiabetesAlgorithm microservice: sends the request, logs the call,
    /// and converts the answer into a ServiceResult (errors converted into the single ErrorDto format).
    /// </summary>
    public class DiabetesAlgorithmService : IDiabetesAlgorithmService
    {
        private readonly HttpClient _httpClient;
        private readonly IOutgoingCallLogger _logger;
        private readonly IErrorService _errorService;
        private readonly ILogger<DiabetesAlgorithmService> _applicationLogger;

        public DiabetesAlgorithmService(HttpClient httpClient, IOutgoingCallLogger logger, IErrorService errorService, ILogger<DiabetesAlgorithmService> applicationLogger)
        {
            _httpClient = httpClient;
            _logger = logger;
            _errorService = errorService;
            _applicationLogger = applicationLogger;
        }

        /// <summary>
        /// Sends the birthday, the gender and the commentaries of a patient to DiabetesAlgorithm to calculate the risk.
        /// </summary>
        /// <param name="examRequest">The information needed for the calculation.</param>
        /// <param name="token">The bearer token of the connected user.</param>
        /// <returns>The risk level and its title, or the errors and their status code.</returns>
        public async Task<ServiceResult<ExamResultDto>> DiabeteResultRequest(ExamRequestModel examRequest, string token)
        {
            ServiceResult<ExamResultDto> result = new ServiceResult<ExamResultDto>();

            string url = "Diabete/RequestExamen";

            HttpRequestMessage requete = new HttpRequestMessage(HttpMethod.Post, url);
            requete.Headers.Add("Authorization", token);
            requete.Content = JsonContent.Create(examRequest);

            HttpResponseMessage reponse = await RequestTool.SendRequest(_httpClient, requete, "DiabetesAlgorithm", _applicationLogger);

            await _logger.LogCall("DiabetesAlgorithm", url, reponse);

            // ERRORS
            if (!reponse.IsSuccessStatusCode)
            {
                result.StatusCode = (int)reponse.StatusCode;
                result.Errors = await _errorService.ConvertErrors(reponse);
                return result;
            }

            ExamResultDto? examResult = await reponse.Content.ReadFromJsonAsync<ExamResultDto>();
            if (examResult == null)
            {
                result.StatusCode = 500;
                result.Errors = new List<ErrorDto> { new ErrorDto { Message = FactoryRessource.UnexpectedError } };
                _applicationLogger.LogError(FactoryRessource.InvalidResponseDiabete);
                return result;
            }

            result.Data = examResult;
            return result;
        }

    }
}
