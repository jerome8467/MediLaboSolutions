using Factory.Engine.Dto.Error;
using Factory.Engine.Service.Interface;
using Factory.Ressource;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Factory.Engine.Service
{
    public class ErrorService : IErrorService
    {
        // Same settings as ReadFromJsonAsync (names not case sensitive)
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        /// <summary>
        /// Converts the error answer of a microservice into the single ErrorDto format.
        /// Reads the three formats sent by the microservices: ASP.NET validation (errors),
        /// validation by the service (errorMessage) and not found (message).
        /// If the answer is empty or unreadable, returns the UnexpectedError message.
        /// </summary>
        /// <param name="reponse">The error answer of the microservice.</param>
        /// <returns>The list of errors in the single format.</returns>
        public async Task<List<ErrorDto>> ConvertErrors(HttpResponseMessage reponse)
        {
            List<ErrorDto> errors = new List<ErrorDto>();
            string contenu = await reponse.Content.ReadAsStringAsync();

            try
            {
                // 400 [ApiController] : { "errors": { "LastName": [ "..." ] } }
                if (contenu.Contains("\"errors\""))
                {
                    ValidationProblemDetails? problem = JsonSerializer.Deserialize<ValidationProblemDetails>(contenu, _jsonOptions);
                    if (problem != null)
                    {
                        foreach (KeyValuePair<string, string[]> field in problem.Errors)
                        {
                            foreach (string message in field.Value)
                            {
                                errors.Add(new ErrorDto { Field = field.Key, Message = message });
                            }
                        }
                    }
                }
                // 400 service : [ { "memberNames": [ "LastName" ], "errorMessage": "..." } ]
                else if (contenu.Contains("\"errorMessage\""))
                {
                    List<MicroserviceErrorDto>? listErrors = JsonSerializer.Deserialize<List<MicroserviceErrorDto>>(contenu, _jsonOptions);
                    if (listErrors != null)
                    {
                        foreach (MicroserviceErrorDto error in listErrors)
                        {
                            ErrorDto errorDto = new ErrorDto();
                            errorDto.Message = error.ErrorMessage ?? string.Empty;

                            if (error.MemberNames != null && error.MemberNames.Count > 0)
                                errorDto.Field = error.MemberNames[0];

                            errors.Add(errorDto);
                        }
                    }
                }
                // 404 : { "message": "..." }
                else if (contenu.Contains("\"message\""))
                {
                    MicroserviceErrorDto? error = JsonSerializer.Deserialize<MicroserviceErrorDto>(contenu, _jsonOptions);
                    if (error != null)
                        errors.Add(new ErrorDto { Message = error.Message ?? string.Empty });
                }
            }
            catch (JsonException)
            {
                // Malformed JSON : treated as an unreadable answer below
                errors.Clear();
            }

            // Empty or unreadable answer (500, unknown format)
            if (errors.Count == 0)
                errors.Add(new ErrorDto { Message = FactoryRessource.UnexpectedError });

            return errors;
        }

        /// <summary>
        /// Converts the binding errors of a request received by Factory into the single ErrorDto format.
        /// The technical message of ASP.NET goes to the log, the user gets the InvalidValue message.
        /// </summary>
        /// <param name="modelState">The binding errors of the request.</param>
        /// <param name="logger">The logger used for the technical messages.</param>
        /// <returns>The list of errors, one per invalid field.</returns>
        public List<ErrorDto> ConvertModelState(ModelStateDictionary modelState, ILogger logger)
        {
            List<ErrorDto> errors = new List<ErrorDto>();

            foreach (KeyValuePair<string, ModelStateEntry> field in modelState)
            {
                foreach (ModelError error in field.Value.Errors)
                {
                    // ASP.NET message (english, technical) : log only
                    logger.LogWarning("\nFIELD: {field} \nERROR: {error}", field.Key, error.ErrorMessage);

                    errors.Add(new ErrorDto { Field = field.Key, Message = FactoryRessource.InvalidValue });
                }
            }

            return errors;
        }

        ///////////////// PRIVATE CLASS /////////////////
        private class MicroserviceErrorDto
        {
            public List<string>? MemberNames { get; set; }
            public string? ErrorMessage { get; set; }
            public string? Message { get; set; }
        }
    }
}