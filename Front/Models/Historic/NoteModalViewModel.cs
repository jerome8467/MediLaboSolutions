namespace Front.Models.Historic
{
    public class NoteModalViewModel
    {
        public string ModalId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? NoteId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string Commentary { get; set; } = string.Empty;
    }
}