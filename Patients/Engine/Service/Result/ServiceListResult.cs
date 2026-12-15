using System.ComponentModel.DataAnnotations;

namespace Patients.Engine.Service.Result
{
    public class ServiceListResult<T>
    {
        public List<ValidationResult> Errors { get; set; } = new List<ValidationResult>();
        public T? Data { get; set; }
        public int? TotalPages { get; set; }
        public int? TotalCount { get; set; }
    }
}
