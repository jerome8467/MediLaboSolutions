using System.ComponentModel.DataAnnotations;

namespace Users.Engine.Service.Result
{
    public class ServiceResult<T>
    {
        public List<ValidationResult> Errors { get; set; } = new List<ValidationResult>();
        public T? Data { get; set; }
    }
}
