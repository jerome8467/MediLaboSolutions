namespace Front.Engine.Service.Result
{

    /// <summary>
    /// Result returned by a service of the Front: the data, or the errors in the format expected by the view.
    /// </summary>
    /// <typeparam name="TData">The type of the data.</typeparam>
    /// <typeparam name="TError">The type of the errors (List of ErrorDto, or LoginErrorViewModel for the login).</typeparam>
    public class ServiceResult<TData, TError>
    {
        public TData? Data { get; set; }
        public TError? Error { get; set; }
    }
}