using System.ComponentModel.DataAnnotations;

namespace Patients.Engine.Service.Result
{

    /// <summary>
    /// Result of a paginated list: the data with the total number of pages and patients, or the list of errors.
    /// </summary>
    /// <typeparam name="T">The type of the list returned when the operation succeeds.</typeparam>
    public class ServiceListResult<T>
    {
        public List<ValidationResult> Errors { get; set; } = new List<ValidationResult>();
        public T? Data { get; set; }
        public int? TotalPages { get; set; }
        public int? TotalCount { get; set; }
    }
}
