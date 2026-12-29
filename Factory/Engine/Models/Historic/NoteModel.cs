namespace Factory.Engine.Models.Historic
{

    /// <summary>
    /// Note received from the Front to create a note. Only the patient id is checked by Factory, the rest is validated by Historic.
    /// </summary>
    public class NoteModel
    {
        public int? PatientId { get; set; }
        public string Commentary { get; set; } = string.Empty;
    }
}
