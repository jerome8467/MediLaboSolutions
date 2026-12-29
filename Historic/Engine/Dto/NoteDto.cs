namespace Historic.Engine.Dto
{

    /// <summary>
    /// Note returned by the API. The MongoDB ObjectId is converted into a string.
    /// </summary>
    public class NoteDto
    {
        public string Id { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string Commentary { get; set; } = string.Empty;
    }
}
