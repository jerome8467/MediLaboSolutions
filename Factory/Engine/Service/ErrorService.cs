using Factory.Engine.Dto.Error;
using Factory.Engine.Service.Interface;
using Factory.Ressource;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace Factory.Engine.Service
{
    public class ErrorService : IErrorService
    {
        // Same settings as ReadFromJsonAsync (names not case sensitive)
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web);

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
    }
}