namespace Factory.Engine.Dto.Historic
{

    // IN : note from MicroService Historic
    // OUT : inside the Praticien patient file, sent to the Front 
    public class NoteDto
    {
        public string Id { get; set; } = string.Empty;
        public int PatientId { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string Commentary { get; set; } = string.Empty;
    }
}
