using Front.Engine.Dto.Error;

namespace Front.Models.Patient
{

    /// <summary>
    /// Data of a patient modal: empty to create a patient, filled to update one.
    /// </summary>
    public class PatientModalViewModel
    {
        public string ModalId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public int? PatientId { get; set; }
        public PatientViewModel Patient { get; set; } = new PatientViewModel();
        public List<ErrorDto>? Errors { get; set; }
    }
}