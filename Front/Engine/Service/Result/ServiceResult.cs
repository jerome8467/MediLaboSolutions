namespace Front.Engine.Service.Result
{
    public class ServiceResult<TData, TError>
    {
        public TData? Data { get; set; }
        public TError? Error { get; set; }
    }
}