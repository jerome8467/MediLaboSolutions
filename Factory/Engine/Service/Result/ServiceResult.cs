
namespace Factory.Engine.Service.Result
{
    public class ServiceResult<T>
    {
        public T? Data { get; set; }
        public int StatusCode { get; set; }
        public string? Error { get; set; }
    }
}
