using Factory.Engine.Dto.Error;

namespace Factory.Engine.Service.Result
{

    /// <summary>
    /// Result returned by a service of Factory: the data, or the errors with the status code to send back.
    /// </summary>
    /// <typeparam name="T">The type of the data returned when the operation succeeds.</typeparam>
    public class ServiceResult<T>
    {
        public T? Data { get; set; }
        public int StatusCode { get; set; }
        public List<ErrorDto>? Errors { get; set; }
    }
}
