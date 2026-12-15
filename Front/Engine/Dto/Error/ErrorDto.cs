namespace Front.Engine.Dto.Error
{
    public class ErrorDto
    {
        // Users and service validation : { "errorMessage": "..." }
        public string? ErrorMessage { get; set; }

        // Not found (Patients, Historic) : { "message": "..." }
        public string? Message { get; set; }
    }
}