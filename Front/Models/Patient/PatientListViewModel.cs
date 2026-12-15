namespace Front.Models.Patient
{
    public class PatientListViewModel
    {
        public PatientsFiltreViewModel Filtre { get; set; } = new PatientsFiltreViewModel();
        public List<PatientItemViewModel> Patients { get; set; } = new List<PatientItemViewModel>();
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public int FirstRow { get; set; }
        public int LastRow { get; set; }
        public List<int> Pages { get; set; } = new List<int>();
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
        public string? ErrorMessage { get; set; }
    }
}