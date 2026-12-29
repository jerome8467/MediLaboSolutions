namespace Front.Engine.Dto.Historic
{

    /// <summary>
    /// Note sent by Factory. The id is the MongoDB ObjectId converted into a string.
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