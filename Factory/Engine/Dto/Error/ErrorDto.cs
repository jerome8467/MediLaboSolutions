namespace Factory.Engine.Dto.Error
{

    /// <summary>
    /// OUT: single error format sent to the Front.
    /// </summary>
    public class ErrorDto
    { 
        public string? Field { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}