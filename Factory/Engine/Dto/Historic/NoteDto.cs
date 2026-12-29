namespace Factory.Engine.Dto.Historic
{

    /// <summary>
    /// IN: note received from Historic.
    /// OUT: inside the file of the Praticien, sent to the Front.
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
