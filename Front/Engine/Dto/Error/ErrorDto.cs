namespace Front.Engine.Dto.Error
{

    /// <summary>
    /// Single error format read by the Front: Field and Message for Factory, ErrorMessage for Users.
    /// </summary>
    public class ErrorDto
    {
        // FACTORY & GLOBAL ERROR
        public string? Field { get; set; }
        public string? Message { get; set; }


        // USER ERROR
        public string? ErrorMessage { get; set; }
    }
}