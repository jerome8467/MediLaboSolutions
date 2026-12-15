using Factory.Engine.Dto.Error;

namespace Factory.Engine.Service.Interface
{
    public interface IErrorService
    {
        Task<List<ErrorDto>> ConvertErrors(HttpResponseMessage reponse);
    }
}