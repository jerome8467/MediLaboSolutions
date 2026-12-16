using Front.Engine.Dto.Error;
using Front.Engine.Dto.Patient;

namespace Front.Models.Patient
{

    public class PatientsListViewModel
    {
        public List<PatientsListDto.PatientItem> Patients { get; set; } = new List<PatientsListDto.PatientItem>();
        public PatientsFiltreViewModel Filtre { get; set; } = new PatientsFiltreViewModel();
        public PaginationViewModel Pagination { get; set; } = new PaginationViewModel();
        public List<ErrorDto>? Errors { get; set; }
    }
}