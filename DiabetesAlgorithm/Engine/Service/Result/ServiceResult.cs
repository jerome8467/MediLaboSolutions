using System.ComponentModel.DataAnnotations;

namespace DiabetesAlgorithm.Engine.Service.Result
{

    /// <summary>
    /// Result returned by a service of DiabetesAlgorithm: the data if the operation succeeded, or the list of errors.
    /// </summary>
    /// <typeparam name="T">The type of the data returned when the operation succeeds.</typeparam>
    public class ServiceResult<T>
    {
        public List<ValidationResult> Errors { get; set; } = new List<ValidationResult>();
        public T? Data { get; set; }
    }
}
