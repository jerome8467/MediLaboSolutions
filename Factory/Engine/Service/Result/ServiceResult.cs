using Factory.Engine.Dto.Error;

namespace Factory.Engine.Service.Result
{
    public class ServiceResult<T>
    {
        public T? Data { get; set; }
        public int StatusCode { get; set; }
        public List<ErrorDto>? Errors { get; set; }
    }
}
