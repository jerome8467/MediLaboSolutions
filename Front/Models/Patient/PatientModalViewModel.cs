using Front.Engine.Dto.Error;

namespace Front.Models.Patient
{
    public class PatientModalViewModel
    {
        public string ModalId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int? PatientId { get; set; }
        public PatientViewModel Patient { get; set; } = new PatientViewModel();
        public List<ErrorDto>? Errors { get; set; }
    }
}