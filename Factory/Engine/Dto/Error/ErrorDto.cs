namespace Factory.Engine.Dto.Error
{

    // OUT : single error format sent to the Front
    public class ErrorDto
    {
        
        public string? Field { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}