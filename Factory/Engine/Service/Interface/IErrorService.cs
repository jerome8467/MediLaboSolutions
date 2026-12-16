using Factory.Engine.Dto.Error;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Factory.Engine.Service.Interface
{
    public interface IErrorService
    {
        Task<List<ErrorDto>> ConvertErrors(HttpResponseMessage reponse);
        List<ErrorDto> ConvertModelState(ModelStateDictionary modelState, ILogger logger);

    }
}