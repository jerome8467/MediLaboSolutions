namespace Front.Engine.Dto.Error
{
    public class ErrorDto
    {
        // FACTORY & GLOBAL ERROR
        public string? Field { get; set; }
        public string? Message { get; set; }


        // USER ERROR
        public string? ErrorMessage { get; set; }
    }
}